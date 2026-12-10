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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class ModelParameter : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>默认值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultValue")]
        public string DefaultValue{ get; set; }

        /// <summary>
        /// <p>可选值列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnumValueList")]
        public string[] EnumValueList{ get; set; }

        /// <summary>
        /// <p>最大值（仅数值类型有效）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxValue")]
        public float? MaxValue{ get; set; }

        /// <summary>
        /// <p>最小值（仅数值类型有效）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinValue")]
        public float? MinValue{ get; set; }

        /// <summary>
        /// <p>超参名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>超参类型。1-浮点数, 2-整数, 3-字符串</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DefaultValue", this.DefaultValue);
            this.SetParamArraySimple(map, prefix + "EnumValueList.", this.EnumValueList);
            this.SetParamSimple(map, prefix + "MaxValue", this.MaxValue);
            this.SetParamSimple(map, prefix + "MinValue", this.MinValue);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Type", this.Type);
        }
    }
}

