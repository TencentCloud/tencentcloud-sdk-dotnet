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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class SSHConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>是否开启ssh</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public bool? Enable{ get; set; }

        /// <summary>
        /// <p>公钥信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicKey")]
        public string PublicKey{ get; set; }

        /// <summary>
        /// <p>端口号</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public long? Port{ get; set; }

        /// <summary>
        /// <p>登录命令</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginCommand")]
        public string LoginCommand{ get; set; }

        /// <summary>
        /// <p>登录地址是否改变</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAddressChanged")]
        public bool? IsAddressChanged{ get; set; }

        /// <summary>
        /// <p>POD访问信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodSSHInfo")]
        public PodSSHInfo PodSSHInfo{ get; set; }

        /// <summary>
        /// <p>VPC内访问信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcSSHInfoList")]
        public VpcSSHInfo[] VpcSSHInfoList{ get; set; }

        /// <summary>
        /// <p>SSH登陆时系统用户名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SSHUserName")]
        public string SSHUserName{ get; set; }

        /// <summary>
        /// <p>共享网关SSH登陆IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IP")]
        public string IP{ get; set; }

        /// <summary>
        /// <p>SSH凭证列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserCredentialIdList")]
        public string[] UserCredentialIdList{ get; set; }

        /// <summary>
        /// <p>是否关闭 SSH 共享公网访问。仅在 SSHConfig.Enable=true 时生效。false 或未传表示使用共享公网入口；true 表示只开启任务 SSH，不申请共享公网入口。</p><p>默认值：false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisableSharedPublicAccess")]
        public bool? DisableSharedPublicAccess{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamSimple(map, prefix + "PublicKey", this.PublicKey);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "LoginCommand", this.LoginCommand);
            this.SetParamSimple(map, prefix + "IsAddressChanged", this.IsAddressChanged);
            this.SetParamObj(map, prefix + "PodSSHInfo.", this.PodSSHInfo);
            this.SetParamArrayObj(map, prefix + "VpcSSHInfoList.", this.VpcSSHInfoList);
            this.SetParamSimple(map, prefix + "SSHUserName", this.SSHUserName);
            this.SetParamSimple(map, prefix + "IP", this.IP);
            this.SetParamArraySimple(map, prefix + "UserCredentialIdList.", this.UserCredentialIdList);
            this.SetParamSimple(map, prefix + "DisableSharedPublicAccess", this.DisableSharedPublicAccess);
        }
    }
}

