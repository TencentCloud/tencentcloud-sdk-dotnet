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

namespace TencentCloud.Cloudaudit.V20190319.Models
{
    using System.Collections.Generic;

    public class AttributeKeyDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 输入框类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelType")]
        public string LabelType{ get; set; }

        /// <summary>
        /// 初始化展示
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Starter")]
        public string Starter{ get; set; }

        /// <summary>
        /// 展示排序
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Order")]
        public long? Order{ get; set; }

        /// <summary>
        /// AttributeKey值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public string Value{ get; set; }

        /// <summary>
        /// 中文标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Label")]
        public string Label{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LabelType", this.LabelType);
            this.SetParamSimple(map, prefix + "Starter", this.Starter);
            this.SetParamSimple(map, prefix + "Order", this.Order);
            this.SetParamSimple(map, prefix + "Value", this.Value);
            this.SetParamSimple(map, prefix + "Label", this.Label);
        }
    }
}

