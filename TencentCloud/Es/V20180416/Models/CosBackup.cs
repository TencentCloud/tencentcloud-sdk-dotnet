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

namespace TencentCloud.Es.V20180416.Models
{
    using System.Collections.Generic;

    public class CosBackup : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>是否开启cos自动备份</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAutoBackup")]
        public bool? IsAutoBackup{ get; set; }

        /// <summary>
        /// <p>自动备份执行时间（精确到小时）, e.g. &quot;22:00&quot;</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupTime")]
        public string BackupTime{ get; set; }

        /// <summary>
        /// <p>备份快照前缀</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SnapshotName")]
        public string SnapshotName{ get; set; }

        /// <summary>
        /// <p>0 腾讯云仓库; 1 客户仓库</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EsRepositoryType")]
        public ulong? EsRepositoryType{ get; set; }

        /// <summary>
        /// <p>托管快照仓库名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PaasEsRepository")]
        public string PaasEsRepository{ get; set; }

        /// <summary>
        /// <p>客户快照仓库名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserEsRepository")]
        public string UserEsRepository{ get; set; }

        /// <summary>
        /// <p>cos存储文件夹目录</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosBasePath")]
        public string CosBasePath{ get; set; }

        /// <summary>
        /// <p>快照存储周期 单位天</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageDuration")]
        public ulong? StorageDuration{ get; set; }

        /// <summary>
        /// <p>自动备份频率单位小时</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoBackupInterval")]
        public ulong? AutoBackupInterval{ get; set; }

        /// <summary>
        /// <p>备份锁定 0 不锁定; 1 锁定</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosRetention")]
        public ulong? CosRetention{ get; set; }

        /// <summary>
        /// <p>锁定截止日期 2022-12-10T08:34:48.000Z</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetainUntilDate")]
        public string RetainUntilDate{ get; set; }

        /// <summary>
        /// <p>锁定宽限期</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetentionGraceTime")]
        public ulong? RetentionGraceTime{ get; set; }

        /// <summary>
        /// <p>跨地域备份 0 不跨地域; 1 跨地域</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemoteCos")]
        public ulong? RemoteCos{ get; set; }

        /// <summary>
        /// <p>跨地域备份地域名称 ap-guangzhou</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemoteCosRegion")]
        public string RemoteCosRegion{ get; set; }

        /// <summary>
        /// <p>策略名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyName")]
        public string StrategyName{ get; set; }

        /// <summary>
        /// <p>备份索引列表，如果不填表示备份所有索引</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Indices")]
        public string Indices{ get; set; }

        /// <summary>
        /// <p>cos多AZ备份 0 单AZ; 1 多AZ</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MultiAz")]
        public ulong? MultiAz{ get; set; }

        /// <summary>
        /// <p>每节点写入仓库的最大速度 max_snapshot_bytes_per_sec, 默认40m</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxSnapshotPerSec")]
        public string MaxSnapshotPerSec{ get; set; }

        /// <summary>
        /// <p>每节点读取仓库的最大速度 max_restore_bytes_per_sec, 710前默认40m, 710及以后默认无限制</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxRestorePerSec")]
        public string MaxRestorePerSec{ get; set; }

        /// <summary>
        /// <p>策略创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "IsAutoBackup", this.IsAutoBackup);
            this.SetParamSimple(map, prefix + "BackupTime", this.BackupTime);
            this.SetParamSimple(map, prefix + "SnapshotName", this.SnapshotName);
            this.SetParamSimple(map, prefix + "EsRepositoryType", this.EsRepositoryType);
            this.SetParamSimple(map, prefix + "PaasEsRepository", this.PaasEsRepository);
            this.SetParamSimple(map, prefix + "UserEsRepository", this.UserEsRepository);
            this.SetParamSimple(map, prefix + "CosBasePath", this.CosBasePath);
            this.SetParamSimple(map, prefix + "StorageDuration", this.StorageDuration);
            this.SetParamSimple(map, prefix + "AutoBackupInterval", this.AutoBackupInterval);
            this.SetParamSimple(map, prefix + "CosRetention", this.CosRetention);
            this.SetParamSimple(map, prefix + "RetainUntilDate", this.RetainUntilDate);
            this.SetParamSimple(map, prefix + "RetentionGraceTime", this.RetentionGraceTime);
            this.SetParamSimple(map, prefix + "RemoteCos", this.RemoteCos);
            this.SetParamSimple(map, prefix + "RemoteCosRegion", this.RemoteCosRegion);
            this.SetParamSimple(map, prefix + "StrategyName", this.StrategyName);
            this.SetParamSimple(map, prefix + "Indices", this.Indices);
            this.SetParamSimple(map, prefix + "MultiAz", this.MultiAz);
            this.SetParamSimple(map, prefix + "MaxSnapshotPerSec", this.MaxSnapshotPerSec);
            this.SetParamSimple(map, prefix + "MaxRestorePerSec", this.MaxRestorePerSec);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
        }
    }
}

