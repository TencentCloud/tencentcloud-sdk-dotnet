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

    public class ReadOnlyGroup : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 只读组标识
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadOnlyGroupId")]
        public string ReadOnlyGroupId{ get; set; }

        /// <summary>
        /// 只读组名字
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadOnlyGroupName")]
        public string ReadOnlyGroupName{ get; set; }

        /// <summary>
        /// 项目id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public ulong? ProjectId{ get; set; }

        /// <summary>
        /// 主实例id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MasterDBInstanceId")]
        public string MasterDBInstanceId{ get; set; }

        /// <summary>
        /// 最小保留实例数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinDelayEliminateReserve")]
        public long? MinDelayEliminateReserve{ get; set; }

        /// <summary>
        /// 延迟空间大小阈值。单位MB。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxReplayLatency")]
        public long? MaxReplayLatency{ get; set; }

        /// <summary>
        /// 延迟大小开关。0 - 关闭； 1 - 开启。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReplayLatencyEliminate")]
        public long? ReplayLatencyEliminate{ get; set; }

        /// <summary>
        /// 延迟时间大小阈值，单位：秒。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxReplayLag")]
        public float? MaxReplayLag{ get; set; }

        /// <summary>
        /// 延迟时间开关。0 - 关闭； 1 - 开启。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReplayLagEliminate")]
        public long? ReplayLagEliminate{ get; set; }

        /// <summary>
        /// 虚拟网络id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// 子网id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// 地域id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// 地区id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// 状态。枚举值：creating、ok、modifying、deleting、deleted
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 实例详细信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadOnlyDBInstanceList")]
        public DBInstance[] ReadOnlyDBInstanceList{ get; set; }

        /// <summary>
        /// 自动负载均衡开关
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rebalance")]
        public long? Rebalance{ get; set; }

        /// <summary>
        /// 网络信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DBInstanceNetInfo")]
        public DBInstanceNetInfo[] DBInstanceNetInfo{ get; set; }

        /// <summary>
        /// 只读组网络信息列表（此字段已废弃）
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkAccessList")]
        public NetworkAccess[] NetworkAccessList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ReadOnlyGroupId", this.ReadOnlyGroupId);
            this.SetParamSimple(map, prefix + "ReadOnlyGroupName", this.ReadOnlyGroupName);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "MasterDBInstanceId", this.MasterDBInstanceId);
            this.SetParamSimple(map, prefix + "MinDelayEliminateReserve", this.MinDelayEliminateReserve);
            this.SetParamSimple(map, prefix + "MaxReplayLatency", this.MaxReplayLatency);
            this.SetParamSimple(map, prefix + "ReplayLatencyEliminate", this.ReplayLatencyEliminate);
            this.SetParamSimple(map, prefix + "MaxReplayLag", this.MaxReplayLag);
            this.SetParamSimple(map, prefix + "ReplayLagEliminate", this.ReplayLagEliminate);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArrayObj(map, prefix + "ReadOnlyDBInstanceList.", this.ReadOnlyDBInstanceList);
            this.SetParamSimple(map, prefix + "Rebalance", this.Rebalance);
            this.SetParamArrayObj(map, prefix + "DBInstanceNetInfo.", this.DBInstanceNetInfo);
            this.SetParamArrayObj(map, prefix + "NetworkAccessList.", this.NetworkAccessList);
        }
    }
}

