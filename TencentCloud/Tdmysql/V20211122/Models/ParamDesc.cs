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

namespace TencentCloud.Tdmysql.V20211122.Models
{
    using System.Collections.Generic;

    public class ParamDesc : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 参数名字
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Param")]
        public string Param{ get; set; }

        /// <summary>
        /// 当前参数值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public string Value{ get; set; }

        /// <summary>
        /// 设置过的值，参数生效后，该值和value一样。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SetValue")]
        public string SetValue{ get; set; }

        /// <summary>
        /// 系统默认值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Default")]
        public string Default{ get; set; }

        /// <summary>
        /// 参数限制
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Constraint")]
        public ParamConstraint Constraint{ get; set; }

        /// <summary>
        /// 是否有设置过值，false:没有设置过值，true:有设置过值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HaveSetValue")]
        public bool? HaveSetValue{ get; set; }

        /// <summary>
        /// true:需要重启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedRestart")]
        public bool? NeedRestart{ get; set; }

        /// <summary>
        /// 参数描述
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Param", this.Param);
            this.SetParamSimple(map, prefix + "Value", this.Value);
            this.SetParamSimple(map, prefix + "SetValue", this.SetValue);
            this.SetParamSimple(map, prefix + "Default", this.Default);
            this.SetParamObj(map, prefix + "Constraint.", this.Constraint);
            this.SetParamSimple(map, prefix + "HaveSetValue", this.HaveSetValue);
            this.SetParamSimple(map, prefix + "NeedRestart", this.NeedRestart);
            this.SetParamSimple(map, prefix + "Description", this.Description);
        }
    }
}

