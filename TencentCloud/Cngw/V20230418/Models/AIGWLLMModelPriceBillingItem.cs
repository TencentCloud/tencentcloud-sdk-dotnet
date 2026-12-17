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

    public class AIGWLLMModelPriceBillingItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 目录返回的固定计费项编码，不支持自定义条件表达式。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ItemCode")]
        public string ItemCode{ get; set; }

        /// <summary>
        /// 非负十进制人民币单价字符串，最多8位整数和8位小数，允许零价，不支持科学计数法。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Price")]
        public string Price{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ItemCode", this.ItemCode);
            this.SetParamSimple(map, prefix + "Price", this.Price);
        }
    }
}

