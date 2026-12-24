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

    public class LogAnalysisPayItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 权益类型，枚举值：paid 付费订单、granted 赠送权益
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ItemType")]
        public string ItemType{ get; set; }

        /// <summary>
        /// 日志存储量(GB)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogStorage")]
        public long? LogStorage{ get; set; }

        /// <summary>
        /// 日志采集量(GB)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogIngestion")]
        public long? LogIngestion{ get; set; }

        /// <summary>
        /// 权益生效时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BeginTime")]
        public string BeginTime{ get; set; }

        /// <summary>
        /// 权益到期时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// 订单状态，枚举值：0 未购买、1 正常、2 隔离、3 销毁
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderStatus")]
        public long? OrderStatus{ get; set; }

        /// <summary>
        /// 支付模式，枚举值：0 后付费、1 预付费
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayMode")]
        public long? PayMode{ get; set; }

        /// <summary>
        /// 自动续费标志，枚举值：0 未设置、1 自动续费、2 不自动续费（赠送权益恒为 0）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRenew")]
        public long? AutoRenew{ get; set; }

        /// <summary>
        /// 购买时长
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeSpan")]
        public long? TimeSpan{ get; set; }

        /// <summary>
        /// 时长单位
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeUnit")]
        public string TimeUnit{ get; set; }

        /// <summary>
        /// 资源ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ItemType", this.ItemType);
            this.SetParamSimple(map, prefix + "LogStorage", this.LogStorage);
            this.SetParamSimple(map, prefix + "LogIngestion", this.LogIngestion);
            this.SetParamSimple(map, prefix + "BeginTime", this.BeginTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "OrderStatus", this.OrderStatus);
            this.SetParamSimple(map, prefix + "PayMode", this.PayMode);
            this.SetParamSimple(map, prefix + "AutoRenew", this.AutoRenew);
            this.SetParamSimple(map, prefix + "TimeSpan", this.TimeSpan);
            this.SetParamSimple(map, prefix + "TimeUnit", this.TimeUnit);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
        }
    }
}

