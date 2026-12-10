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

    public class DescribeBiddingDetailResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// 出价次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BiddingNum")]
        public ulong? BiddingNum{ get; set; }

        /// <summary>
        /// 竞价开始时间
        /// 格式:YYYY-MM-DD HH:mm:ss
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BiddingStartTime")]
        public string BiddingStartTime{ get; set; }

        /// <summary>
        /// 竞价结束时间
        /// 格式:YYYY-MM-DD HH:mm:ss
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BiddingEndTime")]
        public string BiddingEndTime{ get; set; }

        /// <summary>
        ///  注册时间
        /// 格式:YYYY-MM-DD HH:mm:ss
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegTime")]
        public string RegTime{ get; set; }

        /// <summary>
        /// 过期时间
        /// 格式:YYYY-MM-DD HH:mm:ss
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public string ExpireTime{ get; set; }

        /// <summary>
        /// 删除时间
        /// 格式:YYYY-MM-DD HH:mm:ss
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteTime")]
        public string DeleteTime{ get; set; }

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
        /// 竞价保证金 单位元
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BiddingBondPrice")]
        public ulong? BiddingBondPrice{ get; set; }

        /// <summary>
        /// 2 竞价中  3 等待出价 4 竞价失败 10 竞价持有者赎回
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// 竞价标识，1 领先，2 落后
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BiddingFlag")]
        public ulong? BiddingFlag{ get; set; }

        /// <summary>
        /// 是否退款，yes表示退款，no表示不退款
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BiddingBondRefund")]
        public string BiddingBondRefund{ get; set; }

        /// <summary>
        /// 我的出价 单位元
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BiddingPrice")]
        public ulong? BiddingPrice{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "BiddingNum", this.BiddingNum);
            this.SetParamSimple(map, prefix + "BiddingStartTime", this.BiddingStartTime);
            this.SetParamSimple(map, prefix + "BiddingEndTime", this.BiddingEndTime);
            this.SetParamSimple(map, prefix + "RegTime", this.RegTime);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "DeleteTime", this.DeleteTime);
            this.SetParamSimple(map, prefix + "CurrentPrice", this.CurrentPrice);
            this.SetParamSimple(map, prefix + "CurrentNickname", this.CurrentNickname);
            this.SetParamSimple(map, prefix + "BiddingBondPrice", this.BiddingBondPrice);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "BiddingFlag", this.BiddingFlag);
            this.SetParamSimple(map, prefix + "BiddingBondRefund", this.BiddingBondRefund);
            this.SetParamSimple(map, prefix + "BiddingPrice", this.BiddingPrice);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

