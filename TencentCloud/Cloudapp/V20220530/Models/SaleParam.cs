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

namespace TencentCloud.Cloudapp.V20220530.Models
{
    using System.Collections.Generic;

    public class SaleParam : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>售卖参数标识</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamKey")]
        public string ParamKey{ get; set; }

        /// <summary>
        /// <p>售卖参数的展示名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamKeyName")]
        public string ParamKeyName{ get; set; }

        /// <summary>
        /// <p>参数 Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamId")]
        public string ParamId{ get; set; }

        /// <summary>
        /// <p>参数值 Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamValueId")]
        public string ParamValueId{ get; set; }

        /// <summary>
        /// <p>售卖参数值，当ParamType=Quant时，该值有可能为Null</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamValue")]
        public string ParamValue{ get; set; }

        /// <summary>
        /// <p>售卖参数值的展示名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamValueName")]
        public string ParamValueName{ get; set; }

        /// <summary>
        /// <p>售卖参数的类型，目前支持枚举类Enum/数量类Quant</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamType")]
        public string ParamType{ get; set; }

        /// <summary>
        /// <p>模块ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModuleId")]
        public string ModuleId{ get; set; }

        /// <summary>
        /// <p>模块key</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModuleKey")]
        public string ModuleKey{ get; set; }

        /// <summary>
        /// <p>模块名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModuleName")]
        public string ModuleName{ get; set; }

        /// <summary>
        /// <p>规格单位</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamUnit")]
        public string ParamUnit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ParamKey", this.ParamKey);
            this.SetParamSimple(map, prefix + "ParamKeyName", this.ParamKeyName);
            this.SetParamSimple(map, prefix + "ParamId", this.ParamId);
            this.SetParamSimple(map, prefix + "ParamValueId", this.ParamValueId);
            this.SetParamSimple(map, prefix + "ParamValue", this.ParamValue);
            this.SetParamSimple(map, prefix + "ParamValueName", this.ParamValueName);
            this.SetParamSimple(map, prefix + "ParamType", this.ParamType);
            this.SetParamSimple(map, prefix + "ModuleId", this.ModuleId);
            this.SetParamSimple(map, prefix + "ModuleKey", this.ModuleKey);
            this.SetParamSimple(map, prefix + "ModuleName", this.ModuleName);
            this.SetParamSimple(map, prefix + "ParamUnit", this.ParamUnit);
        }
    }
}

