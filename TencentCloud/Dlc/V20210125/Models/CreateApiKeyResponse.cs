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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class CreateApiKeyResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>API Key ID（唯一标识）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiKeyId")]
        public string ApiKeyId{ get; set; }

        /// <summary>
        /// <p>API Key 名称（用户创建时指定的可读名称）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>API Key 值（完整密钥字符串，用于鉴权时携带在请求头中）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiKey")]
        public string ApiKey{ get; set; }

        /// <summary>
        /// <p>关联的推理服务ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceId")]
        public string ServiceId{ get; set; }

        /// <summary>
        /// <p>关联的推理服务名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceName")]
        public string ServiceName{ get; set; }

        /// <summary>
        /// <p>API Key 状态，可选值：Active（活跃可用）/ Revoked（已停用）。空闲 Key 通常为 Active 状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>应用ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public long? AppId{ get; set; }

        /// <summary>
        /// <p>主账号UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// <p>创建时间（毫秒时间戳）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public ulong? CreateTime{ get; set; }

        /// <summary>
        /// <p>更新时间（毫秒时间戳）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public ulong? UpdateTime{ get; set; }

        /// <summary>
        /// <p>子账号UIN（实际操作者）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubAccountUin")]
        public string SubAccountUin{ get; set; }

        /// <summary>
        /// <p>负载类型编号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkloadId")]
        public string WorkloadId{ get; set; }

        /// <summary>
        /// <p>apikey 过期时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpiresAt")]
        public long? ExpiresAt{ get; set; }

        /// <summary>
        /// <p>通道类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TunnelUrl")]
        public string TunnelUrl{ get; set; }

        /// <summary>
        /// <p>Lab 上 SSH 服务的主机公钥</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostKey")]
        public string HostKey{ get; set; }

        /// <summary>
        /// <p>用户名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("User")]
        public string User{ get; set; }

        /// <summary>
        /// <p>访问地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DashboardUrl")]
        public string DashboardUrl{ get; set; }

        /// <summary>
        /// <p>Key 用途。可选值 serve、ssh、dashboard、proxy。不传时按 serve 处理，但不能显式传 null 或空串</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scope")]
        public string Scope{ get; set; }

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
            this.SetParamSimple(map, prefix + "ApiKeyId", this.ApiKeyId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "ApiKey", this.ApiKey);
            this.SetParamSimple(map, prefix + "ServiceId", this.ServiceId);
            this.SetParamSimple(map, prefix + "ServiceName", this.ServiceName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "SubAccountUin", this.SubAccountUin);
            this.SetParamSimple(map, prefix + "WorkloadId", this.WorkloadId);
            this.SetParamSimple(map, prefix + "ExpiresAt", this.ExpiresAt);
            this.SetParamSimple(map, prefix + "TunnelUrl", this.TunnelUrl);
            this.SetParamSimple(map, prefix + "HostKey", this.HostKey);
            this.SetParamSimple(map, prefix + "User", this.User);
            this.SetParamSimple(map, prefix + "DashboardUrl", this.DashboardUrl);
            this.SetParamSimple(map, prefix + "Scope", this.Scope);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

