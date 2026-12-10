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

namespace TencentCloud.Domain.V20180808.Models
{
    using System.Collections.Generic;

    public class PreAuctionInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// 竞价倒计时
        /// 格式:YYYY-MM-DD HH:mm:ss
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BiddingTime")]
        public string BiddingTime{ get; set; }

        /// <summary>
        /// 出价次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BidCount")]
        public long? BidCount{ get; set; }

        /// <summary>
        /// 当前价格 单位元
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Price")]
        public float? Price{ get; set; }

        /// <summary>
        /// 用户操作 
        /// bid：出价 
        /// noAction：无法操作
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Op")]
        public string Op{ get; set; }

        /// <summary>
        /// 业务ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessId")]
        public string BusinessId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "BiddingTime", this.BiddingTime);
            this.SetParamSimple(map, prefix + "BidCount", this.BidCount);
            this.SetParamSimple(map, prefix + "Price", this.Price);
            this.SetParamSimple(map, prefix + "Op", this.Op);
            this.SetParamSimple(map, prefix + "BusinessId", this.BusinessId);
        }
    }
}

