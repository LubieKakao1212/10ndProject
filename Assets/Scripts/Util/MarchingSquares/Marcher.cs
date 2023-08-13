using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;
using static UnityEngine.Mathf;

namespace Util.MarchingSquares
{
    public static class Marcher
    {
        public static Result March(FiniteGrid<float> values, bool hollow = false)
        {
            return March(values, values.Bounds, hollow);
        }
        
        public static Result March(FiniteGrid<float> values, RectInt bounds, bool hollow = false)
        {
            var size = bounds.size;
            List<Vector3> verticies = new List<Vector3>();
            List<Vector4> uvAndScalars = new List<Vector4>();
            List<int> triangles = new List<int>();
            FiniteGrid<(Edge?, Edge?)> edges = new FiniteGrid<(Edge?, Edge?)>(size - Vector2Int.one);

            for (int y = 0; y < size.y - 1; y++)
                for (int x = 0; x < size.x - 1; x++)
                {
                    int patternConfig = 0;

                    var destPos = new Vector2Int(x, y);
                    var sourcePos = destPos + bounds.position;

                    float d00 = values[sourcePos                   ];
                    float d10 = values[sourcePos + Vector2Int.right];
                    float d11 = values[sourcePos + Vector2Int.one  ];
                    float d01 = values[sourcePos + Vector2Int.up   ];
                    
                    patternConfig |= d11 < 0 ? 0 : 1 << 0;
                    patternConfig |= d10 < 0 ? 0 : 1 << 1;
                    patternConfig |= d00 < 0 ? 0 : 1 << 2;
                    patternConfig |= d01 < 0 ? 0 : 1 << 3;

                    if (patternConfig == 0 || (hollow && patternConfig == 15))
                    {
                        continue;
                    }

                    var patternProvider = MarchingSquaresHelper.GetPattern((byte)patternConfig);
                    
                    //We are comparing to 0 so sm will yield same result as arihmetic mean
                    var pattern = patternProvider.Get((d11 + d10 + d00 + d01) > 0);

                    int vCount = verticies.Count;

                    triangles.AddRange(pattern.Triangles.Select((index) => index + vCount));

                    //Interpolation facctors
                    float i_d01d11 = -d01 / (d11 - d01);
                    float i_d11d10 = -d11 / (d10 - d11);
                    float i_d10d00 = -d10 / (d00 - d10);
                    float i_d00d01 = -d00 / (d01 - d00);

                    float[] interpolators = new float[4]
                    {
                            i_d01d11,
                            i_d11d10,
                            i_d10d00,
                            i_d00d01
                    };

                    pattern.InterpolatedVerticies(interpolators, out Vector2[] squareVerticies, out var e1, out var e2);

                    verticies.AddRange(squareVerticies.Select((v) => new Vector3(x + v.x / 2f, y + v.y / 2f, 0)));
                    uvAndScalars.AddRange(squareVerticies.Select(
                        (v) => new Vector4(
                            (v.x + 1f) / 2f, 
                            (v.y + 1f) / 2f,
                            Lerp(
                                Lerp(d00, d10, v.x),
                                Lerp(d01, d11, v.x),
                                v.y)
                            )));

                    edges[destPos] = (e1, e2);
                }

            return new Result(verticies, triangles, uvAndScalars, edges);
        }

        public struct Result 
        {
            public List<Vector3> verticies { get; }
            public List<int> indicies { get; }
            public List<Vector4> uvAndScalars { get; }

            private FiniteGrid<(Edge?, Edge?)> edges;

            public Result(List<Vector3> verticies, List<int> indicies, List<Vector4> uvAndScalars, FiniteGrid<(Edge?, Edge?)> edges)
            {
                this.verticies = verticies;
                this.indicies = indicies;
                this.edges = edges;
                this.uvAndScalars = uvAndScalars;
            }

            public List<List<Vector2>> GetPaths()
            {
                var paths = new List<List<Vector2>>();

                var size = edges.Bounds.size;

                var visited = new FiniteGrid<int>(size, 
                    edges.Content.Select((e) => (e.Item1 == null ? 0 : 1) + (e.Item2 == null ? 0 : 1)).ToArray()
                    );

                var grid = new FiniteGrid<(Edge?, Edge?)>(size, edges.Content.ToArray());

                foreach (var startPos in edges.Bounds.allPositionsWithin)
                {
                    var vIdx = visited.PosToIndex(startPos);
                    if (visited[vIdx] <= 0)
                    {
                        continue;
                    }
                    else
                    {
                        var idx = grid.PosToIndex(startPos);
                        var startDualEdge = grid[idx];
                        
                        foreach (var startEdge in startDualEdge.EnumerateNotNull())
                        {
                            //Check needed for dual edge tiles
                            if (visited[vIdx] <= 0)
                            {
                                break;
                            }
                            paths.Add(Path(startEdge, startPos, visited, grid));
                        }
                    }
                }

                return paths;
            }

            private List<Vector2> Path(Edge startEdge, Vector2Int startPos, FiniteGrid<int> visited, FiniteGrid<(Edge?, Edge?)> grid)
            {
                List<Vector2> path = new List<Vector2>();

                path.Add(startEdge.p1 / 2f + startPos);
                //decrement counter for source
                visited[startPos]--;

                //--Forward Pass--
                var res = PathPass(startPos, startEdge.p1Side, visited, grid, out var looped, out var interupted);

                if (interupted)
                {
                    throw new ApplicationException("Edge generation error");
                }

                path.Capacity += res.Count;
                path.AddRange(res);

                //--Backward Pass--
                if (!looped)
                {
                    path.Insert(0, startEdge.p2 / 2f + startPos);
                    res = PathPass(startPos, startEdge.p2Side, visited, grid, out looped, out interupted);

                    if (interupted)
                    {
                        throw new ApplicationException("Edge generation error");
                    }
                    
                    path.Capacity += res.Count;

                    //Prepend path
                    res.Reverse();
                    path.InsertRange(0, res);
                }
                else
                {
                    path.Add(startEdge.p1 / 2f + startPos);
                }

                return path;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="startPos"></param>
            /// <param name="dir">direction where to look for next square</param>
            /// <param name="visited"></param>
            /// <param name="grid"></param>
            /// <param name="looped"></param>
            /// <param name="interupted"></param>
            /// <returns></returns>
            private List<Vector2> PathPass(Vector2Int startPos, CardinalDirection dir, FiniteGrid<int> visited, FiniteGrid<(Edge?, Edge?)> grid, out bool looped, out bool interupted)
            {
                var size = grid.Bounds.size;

                //next iteration position
                var pos1 = startPos + dir.ToVector();
                var path = new List<Vector2>();

                //Initialize results to false
                looped = false;
                interupted = false;

                while (true)
                {
                    if (
                        pos1.x < 0 || pos1.x >= size.x ||
                        pos1.y < 0 || pos1.y >= size.y)
                    {
                        //We reached map edge
                        break;
                    }

                    if (visited[pos1] <= 0)
                    {
                        //We looped back to the beginning
                        if (pos1 == startPos)
                        {
                            looped = true;
                            break;
                        }
                        //We didn't loop back, there is an error
                        interupted = true;
                        break;
                    }

                    var dualEdge = grid[pos1];
                    var solved = SolveEdge(dir.Invert(), ref dualEdge);

                    //second exit condidion check
                    //for cells with dual edge
                    if (solved == null)
                    {
                        if (pos1 == startPos)
                        {
                            looped = true;
                            break;
                        }
                        interupted = true;
                        break;
                    }

                    grid[pos1] = dualEdge;
                    visited[pos1]--;

                    var exit = solved.Value;
                    path.Add(exit.exitPoint / 2f + pos1);

                    dir = exit.exitSide;
                    pos1 += exit.exitSide.ToVector();
                }

                return path;
            }

            private (Vector2 exitPoint, CardinalDirection exitSide)? SolveEdge(CardinalDirection entryDirection, ref (Edge? e1, Edge? e2) dualEdge)
            {
                var v = dualEdge.e1?.GetExit(entryDirection);
                if (v != null && v.Value.exitSide != CardinalDirection.None)
                {
                    dualEdge.e1 = null;
                    return v;
                }

                v = dualEdge.e2?.GetExit(entryDirection);             
                if (v != null && v.Value.exitSide != CardinalDirection.None)
                {
                    dualEdge.e2 = null;
                    return v;
                }

                return null;
            }
        }
    }
}