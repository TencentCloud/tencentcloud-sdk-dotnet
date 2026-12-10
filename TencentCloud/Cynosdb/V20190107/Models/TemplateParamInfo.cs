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

    public class TemplateParamInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 当前值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentValue")]
        public string CurrentValue{ get; set; }

        /// <summary>
        /// 默认值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Default")]
        public string Default{ get; set; }

        /// <summary>
        /// 参数类型为enum时可选的值类型集合
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnumValue")]
        public string[] EnumValue{ get; set; }

        /// <summary>
        /// 参数类型为float/integer时的最大值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Max")]
        public string Max{ get; set; }

        /// <summary>
        /// 参数类型为float/integer时的最小值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Min")]
        public string Min{ get; set; }

        /// <summary>
        /// 参数名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamName")]
        public string ParamName{ get; set; }

        /// <summary>
        /// 是否需要重启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedReboot")]
        public long? NeedReboot{ get; set; }

        /// <summary>
        /// 参数描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 参数类型，integer/float/string/enum
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamType")]
        public string ParamType{ get; set; }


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
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "ParamType", this.ParamType);
        }
    }
}

