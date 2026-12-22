public class TimeMap {

    private Dictionary<string, List<(string val, int timestmp)>> _cache;

    public TimeMap() {
        _cache = new Dictionary<string, List<(string val, int timestmp)>>();
    }
    
    public void Set(string key, string value, int timestamp) {
        if (_cache.TryGetValue(key, out List<(string val, int timestmp)> valList)) {
            valList.Add((value, timestamp));
        }
        else {
            _cache.Add(key, new List<(string val, int timestmp)> { (value, timestamp) });
        }
    }
    
    public string Get(string key, int timestamp) {
        if (_cache.TryGetValue(key, out List<(string val, int timestmp)> valList)) {
            return BinarySearch(valList, timestamp);
        }

        return "";
    }

    private string BinarySearch(List<(string val, int timestmp)> valList, int timestamp) {
        var l = 0;
        var r = valList.Count - 1;

        while (l <= r) {
            var m = l + (r - l) / 2;

            if (valList[m].timestmp < timestamp) {
                l = m + 1;
            }
            else if (valList[m].timestmp > timestamp) {
                r = m - 1;
            }
            else {
                return valList[m].val;
            }
        }

        return r >= 0 ? valList[r].val : "";;
    }
}
