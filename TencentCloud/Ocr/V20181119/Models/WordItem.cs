/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Ocr.V20181119.Models
{
    using System.Collections.Generic;

    public class WordItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 文本块内容
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetectedText")]
        public string DetectedText{ get; set; }

        /// <summary>
        /// 四点坐标
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Coord")]
        public Polygon Coord{ get; set; }

        /// <summary>
        /// 描述性信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvancedInfo")]
        public string AdvancedInfo{ get; set; }

        /// <summary>
        /// 单词的四点坐标
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WordCoord")]
        public WordPolygon[] WordCoord{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DetectedText", this.DetectedText);
            this.SetParamObj(map, prefix + "Coord.", this.Coord);
            this.SetParamSimple(map, prefix + "AdvancedInfo", this.AdvancedInfo);
            this.SetParamArrayObj(map, prefix + "WordCoord.", this.WordCoord);
        }
    }
}

