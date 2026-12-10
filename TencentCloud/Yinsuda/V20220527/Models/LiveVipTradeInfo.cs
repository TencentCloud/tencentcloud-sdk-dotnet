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

namespace TencentCloud.Yinsuda.V20220527.Models
{
    using System.Collections.Generic;

    public class LiveVipTradeInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 交易流水号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TradeSerialNo")]
        public string TradeSerialNo{ get; set; }

        /// <summary>
        /// 应用名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppName")]
        public string AppName{ get; set; }

        /// <summary>
        /// 用户标识。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserId")]
        public string UserId{ get; set; }

        /// <summary>
        /// 房间标识。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoomId")]
        public string RoomId{ get; set; }

        /// <summary>
        /// 充值会员天数。
        /// 取值有： 
        /// <li>31</li> <li>93</li><li>186</li> <li>372</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VipDays")]
        public long? VipDays{ get; set; }

        /// <summary>
        /// 订单状态。 
        /// 取值有： 
        /// <li>Success：成功</li><li>Fail：失败</li><li>Processing：订单处理中</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 创建时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TradeSerialNo", this.TradeSerialNo);
            this.SetParamSimple(map, prefix + "AppName", this.AppName);
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
            this.SetParamSimple(map, prefix + "RoomId", this.RoomId);
            this.SetParamSimple(map, prefix + "VipDays", this.VipDays);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
        }
    }
}

