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

namespace TencentCloud.Cls.V20201016.Models
{
    using System.Collections.Generic;

    public class ContentInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 内容格式，支持json，csv，parquet
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Format")]
        public string Format{ get; set; }

        /// <summary>
        /// csv格式内容描述
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Csv")]
        public CsvInfo Csv{ get; set; }

        /// <summary>
        /// json格式内容描述
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Json")]
        public JsonInfo Json{ get; set; }

        /// <summary>
        /// parquet格式内容描述
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Parquet")]
        public ParquetInfo Parquet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Format", this.Format);
            this.SetParamObj(map, prefix + "Csv.", this.Csv);
            this.SetParamObj(map, prefix + "Json.", this.Json);
            this.SetParamObj(map, prefix + "Parquet.", this.Parquet);
        }
    }
}

