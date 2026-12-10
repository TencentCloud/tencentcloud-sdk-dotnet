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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class AIGWMCPToolDBParam : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>参数名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>参数数据类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>参数槽位类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Slot")]
        public string Slot{ get; set; }

        /// <summary>
        /// <p>占位符顺序</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ordinal")]
        public long? Ordinal{ get; set; }

        /// <summary>
        /// <p>limit 槽位的默认值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Default")]
        public long? Default{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Slot", this.Slot);
            this.SetParamSimple(map, prefix + "Ordinal", this.Ordinal);
            this.SetParamSimple(map, prefix + "Default", this.Default);
        }
    }
}

