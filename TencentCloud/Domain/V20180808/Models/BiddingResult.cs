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

    public class BiddingResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 预约ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessID")]
        public string BusinessID{ get; set; }

        /// <summary>
        /// 域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// 当前价格 单位元
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentPrice")]
        public ulong? CurrentPrice{ get; set; }

        /// <summary>
        /// 当前用户昵称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentNickname")]
        public string CurrentNickname{ get; set; }

        /// <summary>
        /// 我的出价 单位元
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BiddingPrice")]
        public ulong? BiddingPrice{ get; set; }

        /// <summary>
        /// 竞价保证金 单位元
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BiddingBondPrice")]
        public ulong? BiddingBondPrice{ get; set; }

        /// <summary>
        /// 竞价结束时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BiddingEndTime")]
        public string BiddingEndTime{ get; set; }

        /// <summary>
        /// 竞价标识，1 领先，2 落后
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BiddingFlag")]
        public ulong? BiddingFlag{ get; set; }

        /// <summary>
        /// 出价次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BiddingNum")]
        public ulong? BiddingNum{ get; set; }

        /// <summary>
        /// 2 竞价中  3 等待出价 4 竞价失败 10 竞价持有者赎回
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BusinessID", this.BusinessID);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "CurrentPrice", this.CurrentPrice);
            this.SetParamSimple(map, prefix + "CurrentNickname", this.CurrentNickname);
            this.SetParamSimple(map, prefix + "BiddingPrice", this.BiddingPrice);
            this.SetParamSimple(map, prefix + "BiddingBondPrice", this.BiddingBondPrice);
            this.SetParamSimple(map, prefix + "BiddingEndTime", this.BiddingEndTime);
            this.SetParamSimple(map, prefix + "BiddingFlag", this.BiddingFlag);
            this.SetParamSimple(map, prefix + "BiddingNum", this.BiddingNum);
            this.SetParamSimple(map, prefix + "Status", this.Status);
        }
    }
}

