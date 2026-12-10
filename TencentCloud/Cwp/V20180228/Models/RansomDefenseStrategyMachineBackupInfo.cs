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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class RansomDefenseStrategyMachineBackupInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 主机Uuid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uuid")]
        public string Uuid{ get; set; }

        /// <summary>
        /// 主机Quuid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Quuid")]
        public string Quuid{ get; set; }

        /// <summary>
        /// 主机名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineName")]
        public string MachineName{ get; set; }

        /// <summary>
        /// 主机实例id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 内网ip
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineIp")]
        public string MachineIp{ get; set; }

        /// <summary>
        /// 外网ip
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineWanIp")]
        public string MachineWanIp{ get; set; }

        /// <summary>
        /// 云标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudTags")]
        public Tag[] CloudTags{ get; set; }

        /// <summary>
        /// 可用区信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionInfo")]
        public RegionInfo RegionInfo{ get; set; }

        /// <summary>
        /// 主机安全标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tag")]
        public MachineTag[] Tag{ get; set; }

        /// <summary>
        /// 防护状态：0关闭，1开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// 策略id，为0时未绑定策略
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyId")]
        public ulong? StrategyId{ get; set; }

        /// <summary>
        /// 硬盘信息，为空时所有硬盘生效：
        /// ;分割 diskId1|diskName1;diskId2|diskName2
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskInfo")]
        public string DiskInfo{ get; set; }

        /// <summary>
        /// 策略名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyName")]
        public string StrategyName{ get; set; }

        /// <summary>
        /// 备份数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupCount")]
        public ulong? BackupCount{ get; set; }

        /// <summary>
        /// 最近一次备份状态：0备份中，1正常，2失败，9暂无备份
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastBackupStatus")]
        public ulong? LastBackupStatus{ get; set; }

        /// <summary>
        /// 最近一次备份失败原因
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastBackupMessage")]
        public string LastBackupMessage{ get; set; }

        /// <summary>
        /// 最近一次备份时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastBackupTime")]
        public string LastBackupTime{ get; set; }

        /// <summary>
        /// 最近一次回滚进度百分比
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RollBackPercent")]
        public ulong? RollBackPercent{ get; set; }

        /// <summary>
        /// 最近一次回滚状态：0进行中，1成功，2失败
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RollBackStatus")]
        public ulong? RollBackStatus{ get; set; }

        /// <summary>
        /// 备份成功次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupSuccessCount")]
        public ulong? BackupSuccessCount{ get; set; }

        /// <summary>
        /// 版本信息：0-基础版 1-专业版 2-旗舰版 3-轻量版
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostVersion")]
        public ulong? HostVersion{ get; set; }

        /// <summary>
        /// 机器所属专区类型 CVM 云服务器, BM 黑石, ECM 边缘计算, LH 轻量应用服务器 ,Other 混合云专区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineType")]
        public string MachineType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Uuid", this.Uuid);
            this.SetParamSimple(map, prefix + "Quuid", this.Quuid);
            this.SetParamSimple(map, prefix + "MachineName", this.MachineName);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "MachineIp", this.MachineIp);
            this.SetParamSimple(map, prefix + "MachineWanIp", this.MachineWanIp);
            this.SetParamArrayObj(map, prefix + "CloudTags.", this.CloudTags);
            this.SetParamObj(map, prefix + "RegionInfo.", this.RegionInfo);
            this.SetParamArrayObj(map, prefix + "Tag.", this.Tag);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "StrategyId", this.StrategyId);
            this.SetParamSimple(map, prefix + "DiskInfo", this.DiskInfo);
            this.SetParamSimple(map, prefix + "StrategyName", this.StrategyName);
            this.SetParamSimple(map, prefix + "BackupCount", this.BackupCount);
            this.SetParamSimple(map, prefix + "LastBackupStatus", this.LastBackupStatus);
            this.SetParamSimple(map, prefix + "LastBackupMessage", this.LastBackupMessage);
            this.SetParamSimple(map, prefix + "LastBackupTime", this.LastBackupTime);
            this.SetParamSimple(map, prefix + "RollBackPercent", this.RollBackPercent);
            this.SetParamSimple(map, prefix + "RollBackStatus", this.RollBackStatus);
            this.SetParamSimple(map, prefix + "BackupSuccessCount", this.BackupSuccessCount);
            this.SetParamSimple(map, prefix + "HostVersion", this.HostVersion);
            this.SetParamSimple(map, prefix + "MachineType", this.MachineType);
        }
    }
}

