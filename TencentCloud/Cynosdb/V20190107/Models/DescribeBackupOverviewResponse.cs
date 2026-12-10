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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class DescribeBackupOverviewResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 备份总容量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupTotalVolume")]
        public float? BackupTotalVolume{ get; set; }

        /// <summary>
        /// 备份快照容量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupSnapshotVolume")]
        public float? BackupSnapshotVolume{ get; set; }

        /// <summary>
        /// 备份逻辑容量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupLogicVolume")]
        public float? BackupLogicVolume{ get; set; }

        /// <summary>
        /// 日志总容量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogTotalVolume")]
        public float? LogTotalVolume{ get; set; }

        /// <summary>
        /// 日志binlog容量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogBinlogVolume")]
        public float? LogBinlogVolume{ get; set; }

        /// <summary>
        /// 日志redolog容量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogRedoLogVolume")]
        public float? LogRedoLogVolume{ get; set; }

        /// <summary>
        /// 跨地域备份总容量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrossTotalVolume")]
        public float? CrossTotalVolume{ get; set; }

        /// <summary>
        /// 跨地域备份容量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrossRegionBackupVolume")]
        public float? CrossRegionBackupVolume{ get; set; }

        /// <summary>
        /// 跨地域日志容量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrossRegionLogVolume")]
        public float? CrossRegionLogVolume{ get; set; }

        /// <summary>
        /// 备份容量详情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupVolumeInfos")]
        public BackupVolumeInfo[] BackupVolumeInfos{ get; set; }

        /// <summary>
        /// 跨地域备份容量详情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrossRegionBackupVolumeInfos")]
        public BackupVolumeInfo[] CrossRegionBackupVolumeInfos{ get; set; }

        /// <summary>
        /// 跨地域信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrossRegions")]
        public string[] CrossRegions{ get; set; }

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
            this.SetParamSimple(map, prefix + "BackupTotalVolume", this.BackupTotalVolume);
            this.SetParamSimple(map, prefix + "BackupSnapshotVolume", this.BackupSnapshotVolume);
            this.SetParamSimple(map, prefix + "BackupLogicVolume", this.BackupLogicVolume);
            this.SetParamSimple(map, prefix + "LogTotalVolume", this.LogTotalVolume);
            this.SetParamSimple(map, prefix + "LogBinlogVolume", this.LogBinlogVolume);
            this.SetParamSimple(map, prefix + "LogRedoLogVolume", this.LogRedoLogVolume);
            this.SetParamSimple(map, prefix + "CrossTotalVolume", this.CrossTotalVolume);
            this.SetParamSimple(map, prefix + "CrossRegionBackupVolume", this.CrossRegionBackupVolume);
            this.SetParamSimple(map, prefix + "CrossRegionLogVolume", this.CrossRegionLogVolume);
            this.SetParamArrayObj(map, prefix + "BackupVolumeInfos.", this.BackupVolumeInfos);
            this.SetParamArrayObj(map, prefix + "CrossRegionBackupVolumeInfos.", this.CrossRegionBackupVolumeInfos);
            this.SetParamArraySimple(map, prefix + "CrossRegions.", this.CrossRegions);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

