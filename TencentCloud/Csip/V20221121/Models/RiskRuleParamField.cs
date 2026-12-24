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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class RiskRuleParamField : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>参数名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Key")]
        public string Key{ get; set; }

        /// <summary>
        /// <p>值类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>控件类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputType")]
        public string InputType{ get; set; }

        /// <summary>
        /// <p>阈值名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Label")]
        public string Label{ get; set; }

        /// <summary>
        /// <p>阈值说明</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>默认值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultValue")]
        public string DefaultValue{ get; set; }

        /// <summary>
        /// <p>可选项</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SelectOption")]
        public RiskRuleParamOption[] SelectOption{ get; set; }

        /// <summary>
        /// <p>格式校验器名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rule")]
        public string Rule{ get; set; }

        /// <summary>
        /// <p>最小值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Min")]
        public ulong? Min{ get; set; }

        /// <summary>
        /// <p>最大值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Max")]
        public ulong? Max{ get; set; }

        /// <summary>
        /// <p>最少元素数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinItems")]
        public ulong? MinItems{ get; set; }

        /// <summary>
        /// <p>最多元素数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxItems")]
        public ulong? MaxItems{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Key", this.Key);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "InputType", this.InputType);
            this.SetParamSimple(map, prefix + "Label", this.Label);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "DefaultValue", this.DefaultValue);
            this.SetParamArrayObj(map, prefix + "SelectOption.", this.SelectOption);
            this.SetParamSimple(map, prefix + "Rule", this.Rule);
            this.SetParamSimple(map, prefix + "Min", this.Min);
            this.SetParamSimple(map, prefix + "Max", this.Max);
            this.SetParamSimple(map, prefix + "MinItems", this.MinItems);
            this.SetParamSimple(map, prefix + "MaxItems", this.MaxItems);
        }
    }
}

