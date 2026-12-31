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

    public class ModifyFileBackupSourceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>备份源 ID（bs-xxx/cfs-xxx/ins-xxx）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupSourceId")]
        public string BackupSourceId{ get; set; }

        /// <summary>
        /// <p>备份源新名称，最长128个字符；与 FileStorageConfig 至少传入其一</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupSourceName")]
        public string BackupSourceName{ get; set; }

        /// <summary>
        /// <p>新的云下 NAS 连接配置（结构体，覆盖式更新）；对 LOCAL_CFS_AGENT 与云上 CFS_AGENT 均生效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileStorageConfig")]
        public FileStorageConfig FileStorageConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BackupSourceId", this.BackupSourceId);
            this.SetParamSimple(map, prefix + "BackupSourceName", this.BackupSourceName);
            this.SetParamObj(map, prefix + "FileStorageConfig.", this.FileStorageConfig);
        }
    }
}

