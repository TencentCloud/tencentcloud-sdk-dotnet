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

    public class CreateFileBackupSourceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>资源类型（值域=BrcProductType）：云上仅 CFS_AGENT；云下 LOCAL_CVM_AGENT / LOCAL_CFS_AGENT / LOCAL_COS_AGENT。本接口不支持 CVM_AGENT/COS_AGENT。</p><p>枚举值：</p><ul><li>CFS_AGENT： 文件系统备份</li><li>LOCAL_CVM_AGENT： 云下本地虚拟机/物理机备份</li><li>LOCAL_CFS_AGENT： 云下本地NAS备份</li><li>LOCAL_COS_AGENT： 云下/第三方对象存储备份</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// <p>云上资源 ID：ResourceType=CFS_AGENT 时必填，为 CFS 文件系统 ID（cfs-xxx）；云下资源（LOCAL_*_AGENT）无需传入</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// <p>备份源名称，最长128个字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupSourceName")]
        public string BackupSourceName{ get; set; }

        /// <summary>
        /// <p>备份代理与资源网络打通所用 VPC ID：云上 CFS_AGENT 作为网络锚点（可选，缺省经挂载点解析）；云下为代理部署 VPC</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>备份代理与资源网络打通所用子网 ID：云上 CFS_AGENT 作为网络锚点（可选，缺省经挂载点解析）；云下为代理部署子网</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// <p>云下 NAS 连接配置，ResourceType=LOCAL_CFS_AGENT 时必填；云上 CFS_AGENT 可选，不传则后端自动解析挂载，传入则以自定义挂载命令覆盖挂载段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileStorageConfig")]
        public FileStorageConfig FileStorageConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "BackupSourceName", this.BackupSourceName);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamObj(map, prefix + "FileStorageConfig.", this.FileStorageConfig);
        }
    }
}

