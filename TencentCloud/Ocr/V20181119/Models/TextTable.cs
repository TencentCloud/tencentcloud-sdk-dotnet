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

    public class TextTable : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 单元格左上角的列索引
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColTl")]
        public long? ColTl{ get; set; }

        /// <summary>
        /// 单元格左上角的行索引
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RowTl")]
        public long? RowTl{ get; set; }

        /// <summary>
        /// 单元格右下角的列索引
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColBr")]
        public long? ColBr{ get; set; }

        /// <summary>
        /// 单元格右下角的行索引
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RowBr")]
        public long? RowBr{ get; set; }

        /// <summary>
        /// 单元格文字
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Text")]
        public string Text{ get; set; }

        /// <summary>
        /// 单元格类型，包含body（表格主体）、header（表头）、footer（表尾）三种
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// 置信度 0 ~100
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Confidence")]
        public long? Confidence{ get; set; }

        /// <summary>
        /// 文本行坐标，以四个顶点坐标表示
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Polygon")]
        public Coord[] Polygon{ get; set; }

        /// <summary>
        /// 此字段为扩展字段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvancedInfo")]
        public string AdvancedInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ColTl", this.ColTl);
            this.SetParamSimple(map, prefix + "RowTl", this.RowTl);
            this.SetParamSimple(map, prefix + "ColBr", this.ColBr);
            this.SetParamSimple(map, prefix + "RowBr", this.RowBr);
            this.SetParamSimple(map, prefix + "Text", this.Text);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Confidence", this.Confidence);
            this.SetParamArrayObj(map, prefix + "Polygon.", this.Polygon);
            this.SetParamSimple(map, prefix + "AdvancedInfo", this.AdvancedInfo);
        }
    }
}

