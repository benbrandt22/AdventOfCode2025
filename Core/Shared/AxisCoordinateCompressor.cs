using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Shared
{
    public class AxisCoordinateCompressor
    {
        private List<long> _sortedUniqueCoordinates;

        public AxisCoordinateCompressor(IEnumerable<long> UncompressedCoordinates)
        {
            _sortedUniqueCoordinates = UncompressedCoordinates
                .Distinct()
                .OrderBy(c => c)
                .SelectMany(c => new[] { c-1, c }) // add "gap values"
                .Append(UncompressedCoordinates.Max()+1) // add final gap value
                .Distinct() // remove duplicates again in case two values were adjacent
                .ToList();
        }

        public int ValueCount => _sortedUniqueCoordinates.Count;

        public int Compress(long value)
        {
            return _sortedUniqueCoordinates.IndexOf(value);
        }

        public long Decompress(int compressedValue)
        {
            return _sortedUniqueCoordinates[compressedValue];
        }
    }
}
