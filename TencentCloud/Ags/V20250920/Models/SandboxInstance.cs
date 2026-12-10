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

    public class SandboxInstance : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>沙箱实例唯一标识符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>所属沙箱工具 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolId")]
        public string ToolId{ get; set; }

        /// <summary>
        /// <p>所属沙箱工具名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolName")]
        public string ToolName{ get; set; }

        /// <summary>
        /// <p>实例状态：STARTING（启动中）、RUNNING（运行中）、STOPPING（停止中）、STOPPED（已停止）、STOP_FAILED（停止失败）、FAILED（失败状态）、RESIZING（规格配置更新中）</p><p>枚举值：</p><ul><li>STARTING： 启动中</li><li>RUNNING： 运行中</li><li>STOPPING： 停止中</li><li>STOPPED： 已停止</li><li>STOP_FAILED： 停止失败</li><li>FAILED： 失败状态</li><li>RESIZING： 规格配置更新中</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>是否常驻实例</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Persistent")]
        public bool? Persistent{ get; set; }

        /// <summary>
        /// <p>超时时间（秒），null 表示无超时设置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeoutSeconds")]
        public ulong? TimeoutSeconds{ get; set; }

        /// <summary>
        /// <p>过期时间（ISO 8601 格式），null 表示无过期时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpiresAt")]
        public string ExpiresAt{ get; set; }

        /// <summary>
        /// <p>停止原因：manual（手动）、timeout（超时）、error（错误）、system（系统），仅在状态为 STOPPED、STOP_FAILED 或 FAILED 时有值。当 provider 停止失败时，状态为 STOP_FAILED，原因为 error</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StopReason")]
        public string StopReason{ get; set; }

        /// <summary>
        /// <p>创建时间（ISO 8601 格式）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>更新时间（ISO 8601 格式）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>存储挂载选项</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MountOptions")]
        public MountOption[] MountOptions{ get; set; }

        /// <summary>
        /// <p>沙箱实例自定义配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomConfiguration")]
        public CustomConfigurationDetail CustomConfiguration{ get; set; }

        /// <summary>
        /// <p>桌面电脑环境类沙箱配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComputerConfiguration")]
        public ComputerConfiguration ComputerConfiguration{ get; set; }

        /// <summary>
        /// <p>网络模式</p><p>枚举值：</p><ul><li>PUBLIC： 公网访问</li><li>SANDBOX： 无网络</li><li>INTERNAL_SERVICE： 腾讯云内部公共服务</li></ul><p>可以覆盖工具级别的网络配置。但如果一个工具本身就不支持 VPC 网络，那么即便在实例设置里选了 VPC 模式，也是无效的</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkMode")]
        public string NetworkMode{ get; set; }

        /// <summary>
        /// <p>沙箱实例元数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Metadata")]
        public MetadataVar[] Metadata{ get; set; }

        /// <summary>
        /// <p>沙箱访问认证模式</p><p>枚举值：</p><ul><li>DEFAULT： 默认，即 TOKEN 认证</li><li>TOKEN： Token认证，即所有端口访问都需携带TOKEN</li><li>NONE： 免认证，即所有端口访问无需携带TOKEN</li><li>PUBLIC： 公开模式，即ENVD管理端口（49983）访问需携带TOKEN，其他端口无需携带TOKEN</li></ul><p>默认值：DEFAULT</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthMode")]
        public string AuthMode{ get; set; }

        /// <summary>
        /// <p>表示发起实例启动并取得该实例的账号 UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubAccountUin")]
        public string SubAccountUin{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "ToolId", this.ToolId);
            this.SetParamSimple(map, prefix + "ToolName", this.ToolName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Persistent", this.Persistent);
            this.SetParamSimple(map, prefix + "TimeoutSeconds", this.TimeoutSeconds);
            this.SetParamSimple(map, prefix + "ExpiresAt", this.ExpiresAt);
            this.SetParamSimple(map, prefix + "StopReason", this.StopReason);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamArrayObj(map, prefix + "MountOptions.", this.MountOptions);
            this.SetParamObj(map, prefix + "CustomConfiguration.", this.CustomConfiguration);
            this.SetParamObj(map, prefix + "ComputerConfiguration.", this.ComputerConfiguration);
            this.SetParamSimple(map, prefix + "NetworkMode", this.NetworkMode);
            this.SetParamArrayObj(map, prefix + "Metadata.", this.Metadata);
            this.SetParamSimple(map, prefix + "AuthMode", this.AuthMode);
            this.SetParamSimple(map, prefix + "SubAccountUin", this.SubAccountUin);
        }
    }
}

