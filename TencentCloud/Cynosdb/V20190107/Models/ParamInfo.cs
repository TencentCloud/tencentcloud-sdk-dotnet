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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class ParamInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>当前值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentValue")]
        public string CurrentValue{ get; set; }

        /// <summary>
        /// <p>默认值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Default")]
        public string Default{ get; set; }

        /// <summary>
        /// <p>参数为enum/string/bool时，可选值列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnumValue")]
        public string[] EnumValue{ get; set; }

        /// <summary>
        /// <p>参数类型为float/integer时的最大值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Max")]
        public string Max{ get; set; }

        /// <summary>
        /// <p>参数类型为float/integer时的最小值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Min")]
        public string Min{ get; set; }

        /// <summary>
        /// <p>参数名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamName")]
        public string ParamName{ get; set; }

        /// <summary>
        /// <p>修改参数后，是否需要重启数据库以使参数生效。</p><p>枚举值：</p><ul><li>0： 不需要重启</li><li>1： 需要重启</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedReboot")]
        public long? NeedReboot{ get; set; }

        /// <summary>
        /// <p>参数类型：integer/float/string/enum/bool</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamType")]
        public string ParamType{ get; set; }

        /// <summary>
        /// <p>匹配类型，multiVal, regex在参数类型是string时使用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MatchType")]
        public string MatchType{ get; set; }

        /// <summary>
        /// <p>匹配目标值，当multiVal时，各个key用;分割</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MatchValue")]
        public string MatchValue{ get; set; }

        /// <summary>
        /// <p>参数描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>是否为全局参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsGlobal")]
        public long? IsGlobal{ get; set; }

        /// <summary>
        /// <p>参数是否可修改</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifiableInfo")]
        public ModifiableInfo ModifiableInfo{ get; set; }

        /// <summary>
        /// <p>是否为函数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsFunc")]
        public bool? IsFunc{ get; set; }

        /// <summary>
        /// <p>函数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Func")]
        public string Func{ get; set; }

        /// <summary>
        /// <p>支持公式的参数的默认公式样式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FuncPattern")]
        public string FuncPattern{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CurrentValue", this.CurrentValue);
            this.SetParamSimple(map, prefix + "Default", this.Default);
            this.SetParamArraySimple(map, prefix + "EnumValue.", this.EnumValue);
            this.SetParamSimple(map, prefix + "Max", this.Max);
            this.SetParamSimple(map, prefix + "Min", this.Min);
            this.SetParamSimple(map, prefix + "ParamName", this.ParamName);
            this.SetParamSimple(map, prefix + "NeedReboot", this.NeedReboot);
            this.SetParamSimple(map, prefix + "ParamType", this.ParamType);
            this.SetParamSimple(map, prefix + "MatchType", this.MatchType);
            this.SetParamSimple(map, prefix + "MatchValue", this.MatchValue);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "IsGlobal", this.IsGlobal);
            this.SetParamObj(map, prefix + "ModifiableInfo.", this.ModifiableInfo);
            this.SetParamSimple(map, prefix + "IsFunc", this.IsFunc);
            this.SetParamSimple(map, prefix + "Func", this.Func);
            this.SetParamSimple(map, prefix + "FuncPattern", this.FuncPattern);
        }
    }
}

