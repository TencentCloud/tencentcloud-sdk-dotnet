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

namespace TencentCloud.Postgres.V20170312.Models
{
    using System.Collections.Generic;

    public class ModifyReadOnlyGroupConfigRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 只读组ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadOnlyGroupId")]
        public string ReadOnlyGroupId{ get; set; }

        /// <summary>
        /// 只读组名称。仅支持长度小于60的中文/英文/数字/"_"/"-"
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadOnlyGroupName")]
        public string ReadOnlyGroupName{ get; set; }

        /// <summary>
        /// 延迟时间配置开关：0关、1开
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReplayLagEliminate")]
        public ulong? ReplayLagEliminate{ get; set; }

        /// <summary>
        /// 延迟日志大小配置开关：0关、1开
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReplayLatencyEliminate")]
        public ulong? ReplayLatencyEliminate{ get; set; }

        /// <summary>
        /// 延迟日志大小阈值，单位MB。当开启延迟日志大小配置，应输入正整数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxReplayLatency")]
        public ulong? MaxReplayLatency{ get; set; }

        /// <summary>
        /// 延迟时间大小阈值，单位s。当开启延迟时间配置时，应输入正整数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxReplayLag")]
        public ulong? MaxReplayLag{ get; set; }

        /// <summary>
        /// 自动负载均衡开关：0关、1开
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rebalance")]
        public ulong? Rebalance{ get; set; }

        /// <summary>
        /// 延迟剔除最小保留实例数。取值范围[0,100]
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinDelayEliminateReserve")]
        public ulong? MinDelayEliminateReserve{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ReadOnlyGroupId", this.ReadOnlyGroupId);
            this.SetParamSimple(map, prefix + "ReadOnlyGroupName", this.ReadOnlyGroupName);
            this.SetParamSimple(map, prefix + "ReplayLagEliminate", this.ReplayLagEliminate);
            this.SetParamSimple(map, prefix + "ReplayLatencyEliminate", this.ReplayLatencyEliminate);
            this.SetParamSimple(map, prefix + "MaxReplayLatency", this.MaxReplayLatency);
            this.SetParamSimple(map, prefix + "MaxReplayLag", this.MaxReplayLag);
            this.SetParamSimple(map, prefix + "Rebalance", this.Rebalance);
            this.SetParamSimple(map, prefix + "MinDelayEliminateReserve", this.MinDelayEliminateReserve);
        }
    }
}

