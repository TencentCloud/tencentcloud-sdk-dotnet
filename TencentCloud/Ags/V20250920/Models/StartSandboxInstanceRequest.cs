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

namespace TencentCloud.Ags.V20250920.Models
{
    using System.Collections.Generic;

    public class StartSandboxInstanceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>沙箱工具 ID，与 ToolName 至少有一个要填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolId")]
        public string ToolId{ get; set; }

        /// <summary>
        /// <p>沙箱工具名称，与 ToolId 至少有一个要填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolName")]
        public string ToolName{ get; set; }

        /// <summary>
        /// <p>待克隆的源沙箱 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceInstanceId")]
        public string SourceInstanceId{ get; set; }

        /// <summary>
        /// <p>待启动的沙箱快照 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SnapshotId")]
        public string SnapshotId{ get; set; }

        /// <summary>
        /// <p>超时时间，超过这个时间就自动回收实例。支持格式：5m、300s、1h 等，默认 5m。最小 30s，最大 24h</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timeout")]
        public string Timeout{ get; set; }

        /// <summary>
        /// <p>幂等性 Token，长度不超过 64 字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientToken")]
        public string ClientToken{ get; set; }

        /// <summary>
        /// <p>沙箱实例存储挂载配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MountOptions")]
        public MountOption[] MountOptions{ get; set; }

        /// <summary>
        /// <p>沙箱实例自定义配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomConfiguration")]
        public CustomConfiguration CustomConfiguration{ get; set; }

        /// <summary>
        /// <p>沙箱访问认证模式</p><p>枚举值：</p><ul><li>DEFAULT： 默认，即TOKEN认证</li><li>TOKEN： Token认证，即所有端口访问都需携带Token</li><li>NONE： 免认证，即所有端口访问无需携带Token</li><li>PUBLIC： 公开模式，即ENVD管理端口（49983）访问需携带Token，其他端口无需携带Token</li></ul><p>默认值：DEFAULT</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthMode")]
        public string AuthMode{ get; set; }

        /// <summary>
        /// <p>沙箱元数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Metadata")]
        public MetadataVar[] Metadata{ get; set; }

        /// <summary>
        /// <p>启动沙箱实例时追加挂载规则，仅支持 volume、cfs、cos、image</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageMounts")]
        public StorageMount[] StorageMounts{ get; set; }

        /// <summary>
        /// <p>实例启动模式。DEFAULT：使用原有同步创建流程，为默认值；WAIT_UNTIL_HEALTHY：使用持久化后台创建流程，受理后可能返回 STARTING，需查询实例状态确认最终结果，当前仅支持WAA沙箱和GPU沙箱。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartMode")]
        public string StartMode{ get; set; }

        /// <summary>
        /// <p>桌面电脑环境类沙箱配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComputerConfiguration")]
        public ComputerConfiguration ComputerConfiguration{ get; set; }

        /// <summary>
        /// <p>指定配额组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaGroupId")]
        public string QuotaGroupId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ToolId", this.ToolId);
            this.SetParamSimple(map, prefix + "ToolName", this.ToolName);
            this.SetParamSimple(map, prefix + "SourceInstanceId", this.SourceInstanceId);
            this.SetParamSimple(map, prefix + "SnapshotId", this.SnapshotId);
            this.SetParamSimple(map, prefix + "Timeout", this.Timeout);
            this.SetParamSimple(map, prefix + "ClientToken", this.ClientToken);
            this.SetParamArrayObj(map, prefix + "MountOptions.", this.MountOptions);
            this.SetParamObj(map, prefix + "CustomConfiguration.", this.CustomConfiguration);
            this.SetParamSimple(map, prefix + "AuthMode", this.AuthMode);
            this.SetParamArrayObj(map, prefix + "Metadata.", this.Metadata);
            this.SetParamArrayObj(map, prefix + "StorageMounts.", this.StorageMounts);
            this.SetParamSimple(map, prefix + "StartMode", this.StartMode);
            this.SetParamObj(map, prefix + "ComputerConfiguration.", this.ComputerConfiguration);
            this.SetParamSimple(map, prefix + "QuotaGroupId", this.QuotaGroupId);
        }
    }
}

