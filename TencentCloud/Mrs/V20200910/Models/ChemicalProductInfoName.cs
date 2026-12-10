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

namespace TencentCloud.Mrs.V20200910.Models
{
    using System.Collections.Generic;

    public class ChemicalProductInfoName : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 文本内容
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Text")]
        public string Text{ get; set; }

        /// <summary>
        /// 通用名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GenericName")]
        public string GenericName{ get; set; }

        /// <summary>
        /// 品牌名
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BarndName")]
        [System.Obsolete]
        public string BarndName{ get; set; }

        /// <summary>
        /// 英文名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnName")]
        public string EnName{ get; set; }

        /// <summary>
        /// 拼音
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Pinyin")]
        public string Pinyin{ get; set; }

        /// <summary>
        /// 品牌名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BrandName")]
        public string BrandName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Text", this.Text);
            this.SetParamSimple(map, prefix + "GenericName", this.GenericName);
            this.SetParamSimple(map, prefix + "BarndName", this.BarndName);
            this.SetParamSimple(map, prefix + "EnName", this.EnName);
            this.SetParamSimple(map, prefix + "Pinyin", this.Pinyin);
            this.SetParamSimple(map, prefix + "BrandName", this.BrandName);
        }
    }
}

