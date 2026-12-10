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

namespace TencentCloud.Rce.V20260130.Models
{
    using System.Collections.Generic;

    public class Order : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>订单ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderId")]
        public string OrderId{ get; set; }

        /// <summary>
        /// <p>订单金额</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Amount")]
        public Amount Amount{ get; set; }

        /// <summary>
        /// <p>商品信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Items")]
        public Item[] Items{ get; set; }

        /// <summary>
        /// <p>物流信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Delivery")]
        public Delivery Delivery{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OrderId", this.OrderId);
            this.SetParamObj(map, prefix + "Amount.", this.Amount);
            this.SetParamArrayObj(map, prefix + "Items.", this.Items);
            this.SetParamObj(map, prefix + "Delivery.", this.Delivery);
        }
    }
}

