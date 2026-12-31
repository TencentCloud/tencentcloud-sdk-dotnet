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

    public class FileBackupSource : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>数据源ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupSourceId")]
        public string BackupSourceId{ get; set; }

        /// <summary>
        /// <p>数据源名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupSourceName")]
        public string BackupSourceName{ get; set; }

        /// <summary>
        /// <p>数据源类型</p><p>枚举值：</p><ul><li>CFS_AGENT： 腾讯云文件存储</li><li>LOCAL_CVM_AGENT： 本地服务器文件（云下虚拟机/物理机）</li><li>LOCAL_CFS_AGENT： 非腾讯云文件存储（云下本地 NAS）</li><li>LOCAL_COS_AGENT： 云下/第三方对象存储</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// <p>备份客户端状态。仅本地服务器文件（LOCAL_CVM_AGENT）场景有值，其余资源类型为空串。</p><p>枚举值：</p><ul><li>online： 已安装在线</li><li>offline： 已安装离线</li><li>uninstalled： 未安装</li><li>installing： 安装中</li><li>unknown： 未知（agent_status 缺失时兜底）</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentStatus")]
        public string AgentStatus{ get; set; }

        /// <summary>
        /// <p>备份点数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupCount")]
        public long? BackupCount{ get; set; }

        /// <summary>
        /// <p>最近备份时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestBackupTime")]
        public string LatestBackupTime{ get; set; }

        /// <summary>
        /// <p>数据源注册信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MediaConfig")]
        public MediaConfig MediaConfig{ get; set; }

        /// <summary>
        /// <p>数据源对应的腾讯云资源ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudResourceId")]
        public string CloudResourceId{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// <p>数据源对应的产品类型。CFS 资源返回文件系统存储类型；非 CFS 资源无存储类型，返回资源类型标识（resourceType）。</p><p>枚举值：</p><ul><li>SD： CFS标准型</li><li>HP： CFS性能型</li><li>TB： CFS Turbo标准型</li><li>TP： CFS Turbo性能型</li><li>THP： CFS Turbo吞吐型</li><li>CFS_AGENT： 腾讯云文件存储（非 CFS 存储类型时返回）</li><li>LOCAL_CVM_AGENT： 本地服务器（非 CFS 时返回）</li><li>LOCAL_CFS_AGENT： 非腾讯云文件存储（非 CFS 时返回）</li><li>LOCAL_COS_AGENT： 云下/第三方对象存储（非 CFS 时返回）</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductType")]
        public string ProductType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BackupSourceId", this.BackupSourceId);
            this.SetParamSimple(map, prefix + "BackupSourceName", this.BackupSourceName);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "AgentStatus", this.AgentStatus);
            this.SetParamSimple(map, prefix + "BackupCount", this.BackupCount);
            this.SetParamSimple(map, prefix + "LatestBackupTime", this.LatestBackupTime);
            this.SetParamObj(map, prefix + "MediaConfig.", this.MediaConfig);
            this.SetParamSimple(map, prefix + "CloudResourceId", this.CloudResourceId);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "ProductType", this.ProductType);
        }
    }
}

