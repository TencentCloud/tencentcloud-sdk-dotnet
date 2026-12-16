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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class Label : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 列名，可通过 GetTable 接口获取（返回 Table.Columns[].Name）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColumnName")]
        public string ColumnName{ get; set; }

        /// <summary>
        /// 缺失值填充
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MissingValueImputation")]
        public string MissingValueImputation{ get; set; }

        /// <summary>
        /// 数据格式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Format")]
        public string Format{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ColumnName", this.ColumnName);
            this.SetParamSimple(map, prefix + "MissingValueImputation", this.MissingValueImputation);
            this.SetParamSimple(map, prefix + "Format", this.Format);
        }
    }
}

