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

    public class DescribeLogAnalysisPayInfoResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>订单所属租户 AppID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppID")]
        public ulong? AppID{ get; set; }

        /// <summary>
        /// <p>账号ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// <p>账号昵称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NickName")]
        public string NickName{ get; set; }

        /// <summary>
        /// <p>可用日志采集量(GB)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogIngestion")]
        public long? LogIngestion{ get; set; }

        /// <summary>
        /// <p>可用日志存储量(GB)，付费与赠送合并口径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogStorage")]
        public long? LogStorage{ get; set; }

        /// <summary>
        /// <p>已使用量(GB)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedLogStorage")]
        public float? UsedLogStorage{ get; set; }

        /// <summary>
        /// <p>服务生效时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BeginTime")]
        public string BeginTime{ get; set; }

        /// <summary>
        /// <p>服务可用至，付费与赠送取到期更晚的一侧</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>服务器当前时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeNow")]
        public string TimeNow{ get; set; }

        /// <summary>
        /// <p>是否有付费订单，枚举值：1 自购、2 非自购、3 其他自购</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSelfBuy")]
        public long? IsSelfBuy{ get; set; }

        /// <summary>
        /// <p>是否共享给其它账号，枚举值：1 共享、2 非共享、3 其他共享</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsShareToOther")]
        public long? IsShareToOther{ get; set; }

        /// <summary>
        /// <p>公测结束时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BetaEndTime")]
        public string BetaEndTime{ get; set; }

        /// <summary>
        /// <p>权益明细，付费与赠送各一条</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Items")]
        public LogAnalysisPayItem[] Items{ get; set; }

        /// <summary>
        /// <p>订单状态</p><p>枚举值：</p><ul><li>2： 隔离</li><li>1： 正常</li><li>3： 销毁</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderStatus")]
        public long? OrderStatus{ get; set; }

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
            this.SetParamSimple(map, prefix + "AppID", this.AppID);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "NickName", this.NickName);
            this.SetParamSimple(map, prefix + "LogIngestion", this.LogIngestion);
            this.SetParamSimple(map, prefix + "LogStorage", this.LogStorage);
            this.SetParamSimple(map, prefix + "UsedLogStorage", this.UsedLogStorage);
            this.SetParamSimple(map, prefix + "BeginTime", this.BeginTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "TimeNow", this.TimeNow);
            this.SetParamSimple(map, prefix + "IsSelfBuy", this.IsSelfBuy);
            this.SetParamSimple(map, prefix + "IsShareToOther", this.IsShareToOther);
            this.SetParamSimple(map, prefix + "BetaEndTime", this.BetaEndTime);
            this.SetParamArrayObj(map, prefix + "Items.", this.Items);
            this.SetParamSimple(map, prefix + "OrderStatus", this.OrderStatus);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

