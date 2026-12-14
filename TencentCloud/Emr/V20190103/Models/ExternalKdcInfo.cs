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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class ExternalKdcInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>realm域名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealmName")]
        public string RealmName{ get; set; }

        /// <summary>
        /// <p>kdc地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KdcHosts")]
        public string[] KdcHosts{ get; set; }

        /// <summary>
        /// <p>凭据模式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CredentialMode")]
        public string CredentialMode{ get; set; }

        /// <summary>
        /// <p>KAdmin地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KAdminHosts")]
        public string[] KAdminHosts{ get; set; }

        /// <summary>
        /// <p>KAdmin的principal</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KAdminPrincipal")]
        public string KAdminPrincipal{ get; set; }

        /// <summary>
        /// <p>KAdmin密码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KAdminPassword")]
        public string KAdminPassword{ get; set; }

        /// <summary>
        /// <p>凭据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceCredentials")]
        public ServiceCredential[] ServiceCredentials{ get; set; }

        /// <summary>
        /// <p>依赖HDFS服务</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DependServicesHDFS")]
        public ExternalHdfsInfo DependServicesHDFS{ get; set; }

        /// <summary>
        /// <p>依赖zookeeper服务</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DependServicesZooKeeper")]
        public ExternalZkInfo DependServicesZooKeeper{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RealmName", this.RealmName);
            this.SetParamArraySimple(map, prefix + "KdcHosts.", this.KdcHosts);
            this.SetParamSimple(map, prefix + "CredentialMode", this.CredentialMode);
            this.SetParamArraySimple(map, prefix + "KAdminHosts.", this.KAdminHosts);
            this.SetParamSimple(map, prefix + "KAdminPrincipal", this.KAdminPrincipal);
            this.SetParamSimple(map, prefix + "KAdminPassword", this.KAdminPassword);
            this.SetParamArrayObj(map, prefix + "ServiceCredentials.", this.ServiceCredentials);
            this.SetParamObj(map, prefix + "DependServicesHDFS.", this.DependServicesHDFS);
            this.SetParamObj(map, prefix + "DependServicesZooKeeper.", this.DependServicesZooKeeper);
        }
    }
}

