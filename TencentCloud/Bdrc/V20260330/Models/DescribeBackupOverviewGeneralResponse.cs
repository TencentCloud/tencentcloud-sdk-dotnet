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

namespace TencentCloud.Bdrc.V20260330.Models
{
    using System.Collections.Generic;

    public class DescribeBackupOverviewGeneralResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>整机备份（CVM 备份组）概览数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceBackupOverview")]
        public InstanceBackupOverview InstanceBackupOverview{ get; set; }

        /// <summary>
        /// <p>CVM文件备份概览数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileBackupOverview")]
        public FileBackupOverview FileBackupOverview{ get; set; }

        /// <summary>
        /// <p>备份策略概览</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupPolicyOverview")]
        public BackupPolicyOverview BackupPolicyOverview{ get; set; }

        /// <summary>
        /// <p>备份库概览</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupVaultOverview")]
        public BackupVaultOverview BackupVaultOverview{ get; set; }

        /// <summary>
        /// <p>受保护资源概览</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtectedResourceOverview")]
        public ProtectedResourceOverview ProtectedResourceOverview{ get; set; }

        /// <summary>
        /// <p>CFS文件备份概览数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CFSAgentBackupOverview")]
        public FileBackupOverview CFSAgentBackupOverview{ get; set; }

        /// <summary>
        /// <p>COS备份概览数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("COSAgentBackupOverview")]
        public FileBackupOverview COSAgentBackupOverview{ get; set; }

        /// <summary>
        /// <p>非腾讯云虚拟机备份概览数据</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocalCVMAgentBackupOverview")]
        public FileBackupOverview LocalCVMAgentBackupOverview{ get; set; }

        /// <summary>
        /// <p>非腾讯云文件存储备份概览数据</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocalCFSAgentBackupOverview")]
        public FileBackupOverview LocalCFSAgentBackupOverview{ get; set; }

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
            this.SetParamObj(map, prefix + "InstanceBackupOverview.", this.InstanceBackupOverview);
            this.SetParamObj(map, prefix + "FileBackupOverview.", this.FileBackupOverview);
            this.SetParamObj(map, prefix + "BackupPolicyOverview.", this.BackupPolicyOverview);
            this.SetParamObj(map, prefix + "BackupVaultOverview.", this.BackupVaultOverview);
            this.SetParamObj(map, prefix + "ProtectedResourceOverview.", this.ProtectedResourceOverview);
            this.SetParamObj(map, prefix + "CFSAgentBackupOverview.", this.CFSAgentBackupOverview);
            this.SetParamObj(map, prefix + "COSAgentBackupOverview.", this.COSAgentBackupOverview);
            this.SetParamObj(map, prefix + "LocalCVMAgentBackupOverview.", this.LocalCVMAgentBackupOverview);
            this.SetParamObj(map, prefix + "LocalCFSAgentBackupOverview.", this.LocalCFSAgentBackupOverview);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

