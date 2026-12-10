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

namespace TencentCloud.Iotexplorer.V20190423.Models
{
    using System.Collections.Generic;

    public class GetDeviceSumStatisticsResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 激活设备总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActivationCount")]
        public long? ActivationCount{ get; set; }

        /// <summary>
        /// 在线设备总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OnlineCount")]
        public long? OnlineCount{ get; set; }

        /// <summary>
        /// 前一天激活设备数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActivationBeforeDay")]
        public long? ActivationBeforeDay{ get; set; }

        /// <summary>
        /// 前一天活跃设备数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActiveBeforeDay")]
        public long? ActiveBeforeDay{ get; set; }

        /// <summary>
        /// 前一周激活设备数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActivationWeekDayCount")]
        public long? ActivationWeekDayCount{ get; set; }

        /// <summary>
        /// 前一周活跃设备数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActiveWeekDayCount")]
        public long? ActiveWeekDayCount{ get; set; }

        /// <summary>
        /// 上一周激活设备数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActivationBeforeWeekDayCount")]
        public long? ActivationBeforeWeekDayCount{ get; set; }

        /// <summary>
        /// 上一周活跃设备数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActiveBeforeWeekDayCount")]
        public long? ActiveBeforeWeekDayCount{ get; set; }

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
            this.SetParamSimple(map, prefix + "ActivationCount", this.ActivationCount);
            this.SetParamSimple(map, prefix + "OnlineCount", this.OnlineCount);
            this.SetParamSimple(map, prefix + "ActivationBeforeDay", this.ActivationBeforeDay);
            this.SetParamSimple(map, prefix + "ActiveBeforeDay", this.ActiveBeforeDay);
            this.SetParamSimple(map, prefix + "ActivationWeekDayCount", this.ActivationWeekDayCount);
            this.SetParamSimple(map, prefix + "ActiveWeekDayCount", this.ActiveWeekDayCount);
            this.SetParamSimple(map, prefix + "ActivationBeforeWeekDayCount", this.ActivationBeforeWeekDayCount);
            this.SetParamSimple(map, prefix + "ActiveBeforeWeekDayCount", this.ActiveBeforeWeekDayCount);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

