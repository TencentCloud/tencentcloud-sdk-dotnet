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

namespace TencentCloud.Clb.V20180317.Models
{
    using System.Collections.Generic;

    public class ClassicalListener : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>负载均衡监听器ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListenerId")]
        public string ListenerId{ get; set; }

        /// <summary>
        /// <p>负载均衡监听器端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListenerPort")]
        public long? ListenerPort{ get; set; }

        /// <summary>
        /// <p>监听器后端转发端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstancePort")]
        public long? InstancePort{ get; set; }

        /// <summary>
        /// <p>监听器名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListenerName")]
        public string ListenerName{ get; set; }

        /// <summary>
        /// <p>监听器协议类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// <p>会话保持时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionExpire")]
        public long? SessionExpire{ get; set; }

        /// <summary>
        /// <p>是否开启了健康检查：1（开启）、0（关闭）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthSwitch")]
        public long? HealthSwitch{ get; set; }

        /// <summary>
        /// <p>响应超时时间</p><p>单位：秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeOut")]
        public long? TimeOut{ get; set; }

        /// <summary>
        /// <p>检查间隔</p><p>单位：秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntervalTime")]
        public long? IntervalTime{ get; set; }

        /// <summary>
        /// <p>健康阈值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthNum")]
        public long? HealthNum{ get; set; }

        /// <summary>
        /// <p>不健康阈值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnhealthNum")]
        public long? UnhealthNum{ get; set; }

        /// <summary>
        /// <p>传统型公网负载均衡 监听器的请求均衡方法。空字符串或wrr 表示按权重轮询，ip_hash 表示根据访问的源 IP 进行一致性哈希方式来分发，least_conn表示按最小连接数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HttpHash")]
        public string HttpHash{ get; set; }

        /// <summary>
        /// <p>传统型公网负载均衡的 HTTP、HTTPS 监听器的健康检查返回码。具体可参考创建监听器中对该字段的解释</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HttpCode")]
        public long? HttpCode{ get; set; }

        /// <summary>
        /// <p>传统型公网负载均衡的 HTTP、HTTPS 监听器的健康检查路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HttpCheckPath")]
        public string HttpCheckPath{ get; set; }

        /// <summary>
        /// <p>传统型公网负载均衡的 HTTPS 监听器的认证方式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SSLMode")]
        public string SSLMode{ get; set; }

        /// <summary>
        /// <p>传统型公网负载均衡的 HTTPS 监听器的服务端证书 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertId")]
        public string CertId{ get; set; }

        /// <summary>
        /// <p>传统型公网负载均衡的 HTTPS 监听器的客户端证书 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertCaId")]
        public string CertCaId{ get; set; }

        /// <summary>
        /// <p>监听器的状态，0 表示创建中，1 表示运行中</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ListenerId", this.ListenerId);
            this.SetParamSimple(map, prefix + "ListenerPort", this.ListenerPort);
            this.SetParamSimple(map, prefix + "InstancePort", this.InstancePort);
            this.SetParamSimple(map, prefix + "ListenerName", this.ListenerName);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "SessionExpire", this.SessionExpire);
            this.SetParamSimple(map, prefix + "HealthSwitch", this.HealthSwitch);
            this.SetParamSimple(map, prefix + "TimeOut", this.TimeOut);
            this.SetParamSimple(map, prefix + "IntervalTime", this.IntervalTime);
            this.SetParamSimple(map, prefix + "HealthNum", this.HealthNum);
            this.SetParamSimple(map, prefix + "UnhealthNum", this.UnhealthNum);
            this.SetParamSimple(map, prefix + "HttpHash", this.HttpHash);
            this.SetParamSimple(map, prefix + "HttpCode", this.HttpCode);
            this.SetParamSimple(map, prefix + "HttpCheckPath", this.HttpCheckPath);
            this.SetParamSimple(map, prefix + "SSLMode", this.SSLMode);
            this.SetParamSimple(map, prefix + "CertId", this.CertId);
            this.SetParamSimple(map, prefix + "CertCaId", this.CertCaId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
        }
    }
}

