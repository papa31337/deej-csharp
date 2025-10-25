using System.Collections.Generic;
using YamlDotNet.Serialization;

namespace Deej.Models
{
    public class DeejConfig
    {
        [YamlMember(Alias = "slider_mapping")]
        public Dictionary<int, object> SliderMapping { get; set; } = new Dictionary<int, object>();

        [YamlMember(Alias = "invert_sliders")]
        public bool InvertSliders { get; set; } = false;

        [YamlMember(Alias = "com_port")]
        public string ComPort { get; set; } = "COM4";

        [YamlMember(Alias = "baud_rate")]
        public int BaudRate { get; set; } = 9600;

        [YamlMember(Alias = "noise_reduction")]
        public string NoiseReduction { get; set; } = "default";

        public int GetNoiseReductionThreshold()
        {
            return NoiseReduction?.ToLower() switch
            {
                "low" => 5,
                "high" => 20,
                _ => 10 // default
            };
        }

        public List<string> GetProcessesForSlider(int sliderIndex)
        {
            if (!SliderMapping.ContainsKey(sliderIndex))
                return new List<string>();

            var value = SliderMapping[sliderIndex];

            if (value is string str)
            {
                return new List<string> { str.ToLower() };
            }
            else if (value is List<object> list)
            {
                var result = new List<string>();
                foreach (var item in list)
                {
                    result.Add(item.ToString().ToLower());
                }
                return result;
            }

            return new List<string>();
        }
    }
}