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

namespace TencentCloud.Waf.V20180125.Models
{
    using System.Collections.Generic;

    public class ModifySpartaProtectionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// 必填项。域名唯一ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainId")]
        public string DomainId{ get; set; }

        /// <summary>
        /// 必填项。域名所属实例id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceID")]
        public string InstanceID{ get; set; }

        /// <summary>
        /// 证书类型。0：仅配置HTTP监听端口，没有证书1：证书来源为自有证书2：证书来源为托管证书
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertType")]
        public long? CertType{ get; set; }

        /// <summary>
        /// CertType为1时，需要填充此参数，表示自有证书的证书链
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cert")]
        public string Cert{ get; set; }

        /// <summary>
        /// CertType为1时，需要填充此参数，表示自有证书的私钥
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateKey")]
        public string PrivateKey{ get; set; }

        /// <summary>
        /// CertType为2时，需要填充此参数，表示腾讯云SSL平台托管的证书id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SSLId")]
        public string SSLId{ get; set; }

        /// <summary>
        /// waf前是否部署有七层代理服务。0：没有部署代理服务1：有部署代理服务，waf将使用XFF获取客户端IP2：有部署代理服务，waf将使用remote_addr获取客户端IP3：有部署代理服务，waf将使用ip_headers中的自定义header获取客户端IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCdn")]
        public long? IsCdn{ get; set; }

        /// <summary>
        /// 服务配置有HTTPS端口时，HTTPS的回源协议。
        /// http：使用http协议回源，和HttpsUpstreamPort配合使用
        /// https：使用https协议回源
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamScheme")]
        public string UpstreamScheme{ get; set; }

        /// <summary>
        /// HTTPS回源端口,仅UpstreamScheme为http时需要填当前字段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HttpsUpstreamPort")]
        public string HttpsUpstreamPort{ get; set; }

        /// <summary>
        /// 是否开启HTTP强制跳转到HTTPS。0：不强制跳转1：开启强制跳转
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HttpsRewrite")]
        public ulong? HttpsRewrite{ get; set; }

        /// <summary>
        /// 回源类型。0：通过IP回源1：通过域名回源
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamType")]
        public long? UpstreamType{ get; set; }

        /// <summary>
        /// 域名回源时的回源域名。UpstreamType为1时，需要填充此字段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamDomain")]
        public string UpstreamDomain{ get; set; }

        /// <summary>
        /// IP回源时的回源IP列表。UpstreamType为0时，需要填充此字段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcList")]
        public string[] SrcList{ get; set; }

        /// <summary>
        /// 是否开启HTTP2，需要开启HTTPS协议支持。0：关闭1：开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsHttp2")]
        public long? IsHttp2{ get; set; }

        /// <summary>
        /// 是否开启WebSocket支持。0：关闭1：开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsWebsocket")]
        public long? IsWebsocket{ get; set; }

        /// <summary>
        /// 回源负载均衡策略。0：轮询1：IP hash2：加权轮询
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalance")]
        public long? LoadBalance{ get; set; }

        /// <summary>
        /// 是否开启灰度，0表示不开启灰度。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsGray")]
        [System.Obsolete]
        public long? IsGray{ get; set; }

        /// <summary>
        /// 域名所属实例类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Edition")]
        public string Edition{ get; set; }

        /// <summary>
        /// 端口信息，可通过DescribeDomains接口获取具体参数信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ports")]
        public SpartaProtectionPort[] Ports{ get; set; }

        /// <summary>
        /// 是否开启长连接。0： 短连接1： 长连接
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsKeepAlive")]
        public string IsKeepAlive{ get; set; }

        /// <summary>
        /// 目前填0即可。anycast IP类型开关： 0 普通IP 1 Anycast IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Anycast")]
        [System.Obsolete]
        public long? Anycast{ get; set; }

        /// <summary>
        /// 回源IP列表各IP的权重，和SrcList一一对应。当且仅当UpstreamType为0，并且SrcList有多个IP，并且LoadBalance为2时需要填写，否则填 []
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Weights")]
        public long?[] Weights{ get; set; }

        /// <summary>
        /// 是否开启主动健康检测。0：不开启1：开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActiveCheck")]
        public long? ActiveCheck{ get; set; }

        /// <summary>
        /// TLS版本信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TLSVersion")]
        public long? TLSVersion{ get; set; }

        /// <summary>
        /// 加密套件信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ciphers")]
        public long?[] Ciphers{ get; set; }

        /// <summary>
        /// 加密套件模板。0：不支持选择，使用默认模板  1：通用型模板 2：安全型模板3：自定义模板
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CipherTemplate")]
        public long? CipherTemplate{ get; set; }

        /// <summary>
        /// WAF与源站的连接超时时间，默认10s。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyConnectTimeout")]
        public long? ProxyConnectTimeout{ get; set; }

        /// <summary>
        /// WAF与源站的读超时时间，默认300s。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyReadTimeout")]
        public long? ProxyReadTimeout{ get; set; }

        /// <summary>
        /// WAF与源站的写超时时间，默认300s。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxySendTimeout")]
        public long? ProxySendTimeout{ get; set; }

        /// <summary>
        /// WAF回源时的SNI类型。
        /// 0：关闭SNI，不配置client_hello中的server_name
        /// 1：开启SNI，client_hello中的server_name为防护域名
        /// 2：开启SNI，SNI为域名回源时的源站域名
        /// 3：开启SNI，SNI为自定义域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SniType")]
        public long? SniType{ get; set; }

        /// <summary>
        /// SniType为3时，需要填此参数，表示自定义的SNI；
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SniHost")]
        public string SniHost{ get; set; }

        /// <summary>
        /// IsCdn=3时，需要填此参数，表示自定义header
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpHeaders")]
        public string[] IpHeaders{ get; set; }

        /// <summary>
        /// 是否开启XFF重置。0：关闭1：开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("XFFReset")]
        public long? XFFReset{ get; set; }

        /// <summary>
        /// 域名备注信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Note")]
        public string Note{ get; set; }

        /// <summary>
        /// 自定义回源Host。默认为空字符串，表示使用防护域名作为回源Host。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamHost")]
        public string UpstreamHost{ get; set; }

        /// <summary>
        /// 是否开启缓存。 0：关闭 1：开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyBuffer")]
        public long? ProxyBuffer{ get; set; }

        /// <summary>
        /// 是否开启拨测。 0: 禁用拨测 1: 启用拨测。默认启用拨测
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProbeStatus")]
        public long? ProbeStatus{ get; set; }

        /// <summary>
        /// 国密选项。0：不开启国密 1：在原有TLS选项的基础上追加支持国密 2：开启国密并仅支持国密客户端访问
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GmType")]
        public long? GmType{ get; set; }

        /// <summary>
        /// 国密证书类型。0：无国密证书 1：证书来源为自有国密证书 2：证书来源为托管国密证书
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GmCertType")]
        public long? GmCertType{ get; set; }

        /// <summary>
        /// GmCertType为1时，需要填充此参数，表示自有国密证书的证书链
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GmCert")]
        public string GmCert{ get; set; }

        /// <summary>
        /// GmCertType为1时，需要填充此参数，表示自有国密证书的私钥
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GmPrivateKey")]
        public string GmPrivateKey{ get; set; }

        /// <summary>
        /// GmCertType为1时，需要填充此参数，表示自有国密证书的加密证书
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GmEncCert")]
        public string GmEncCert{ get; set; }

        /// <summary>
        /// GmCertType为1时，需要填充此参数，表示自有国密证书的加密证书的私钥
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GmEncPrivateKey")]
        public string GmEncPrivateKey{ get; set; }

        /// <summary>
        /// GmCertType为2时，需要填充此参数，表示腾讯云SSL平台托管的证书id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GmSSLId")]
        public string GmSSLId{ get; set; }

        /// <summary>
        /// 回源策略。
        /// 枚举值：
        /// 0：负载均衡回源（默认值）
        /// 1：分流回源
        /// 2：五元组精准回源，每个服务端口通过 UpstreamIps 单独配置回源 IP。仅高级版及以上可用，且仅支持 IP 回源
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamPolicy")]
        public long? UpstreamPolicy{ get; set; }

        /// <summary>
        /// 分流回源时生效，分流回源的规则。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamRules")]
        public UpstreamRule[] UpstreamRules{ get; set; }

        /// <summary>
        /// 业务场景。0：默认值，表示常规业务场景 1：大模型业务场景
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseCase")]
        public long? UseCase{ get; set; }

        /// <summary>
        /// gzip开关。0：关闭 1：默认值，打开
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gzip")]
        public long? Gzip{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "DomainId", this.DomainId);
            this.SetParamSimple(map, prefix + "InstanceID", this.InstanceID);
            this.SetParamSimple(map, prefix + "CertType", this.CertType);
            this.SetParamSimple(map, prefix + "Cert", this.Cert);
            this.SetParamSimple(map, prefix + "PrivateKey", this.PrivateKey);
            this.SetParamSimple(map, prefix + "SSLId", this.SSLId);
            this.SetParamSimple(map, prefix + "IsCdn", this.IsCdn);
            this.SetParamSimple(map, prefix + "UpstreamScheme", this.UpstreamScheme);
            this.SetParamSimple(map, prefix + "HttpsUpstreamPort", this.HttpsUpstreamPort);
            this.SetParamSimple(map, prefix + "HttpsRewrite", this.HttpsRewrite);
            this.SetParamSimple(map, prefix + "UpstreamType", this.UpstreamType);
            this.SetParamSimple(map, prefix + "UpstreamDomain", this.UpstreamDomain);
            this.SetParamArraySimple(map, prefix + "SrcList.", this.SrcList);
            this.SetParamSimple(map, prefix + "IsHttp2", this.IsHttp2);
            this.SetParamSimple(map, prefix + "IsWebsocket", this.IsWebsocket);
            this.SetParamSimple(map, prefix + "LoadBalance", this.LoadBalance);
            this.SetParamSimple(map, prefix + "IsGray", this.IsGray);
            this.SetParamSimple(map, prefix + "Edition", this.Edition);
            this.SetParamArrayObj(map, prefix + "Ports.", this.Ports);
            this.SetParamSimple(map, prefix + "IsKeepAlive", this.IsKeepAlive);
            this.SetParamSimple(map, prefix + "Anycast", this.Anycast);
            this.SetParamArraySimple(map, prefix + "Weights.", this.Weights);
            this.SetParamSimple(map, prefix + "ActiveCheck", this.ActiveCheck);
            this.SetParamSimple(map, prefix + "TLSVersion", this.TLSVersion);
            this.SetParamArraySimple(map, prefix + "Ciphers.", this.Ciphers);
            this.SetParamSimple(map, prefix + "CipherTemplate", this.CipherTemplate);
            this.SetParamSimple(map, prefix + "ProxyConnectTimeout", this.ProxyConnectTimeout);
            this.SetParamSimple(map, prefix + "ProxyReadTimeout", this.ProxyReadTimeout);
            this.SetParamSimple(map, prefix + "ProxySendTimeout", this.ProxySendTimeout);
            this.SetParamSimple(map, prefix + "SniType", this.SniType);
            this.SetParamSimple(map, prefix + "SniHost", this.SniHost);
            this.SetParamArraySimple(map, prefix + "IpHeaders.", this.IpHeaders);
            this.SetParamSimple(map, prefix + "XFFReset", this.XFFReset);
            this.SetParamSimple(map, prefix + "Note", this.Note);
            this.SetParamSimple(map, prefix + "UpstreamHost", this.UpstreamHost);
            this.SetParamSimple(map, prefix + "ProxyBuffer", this.ProxyBuffer);
            this.SetParamSimple(map, prefix + "ProbeStatus", this.ProbeStatus);
            this.SetParamSimple(map, prefix + "GmType", this.GmType);
            this.SetParamSimple(map, prefix + "GmCertType", this.GmCertType);
            this.SetParamSimple(map, prefix + "GmCert", this.GmCert);
            this.SetParamSimple(map, prefix + "GmPrivateKey", this.GmPrivateKey);
            this.SetParamSimple(map, prefix + "GmEncCert", this.GmEncCert);
            this.SetParamSimple(map, prefix + "GmEncPrivateKey", this.GmEncPrivateKey);
            this.SetParamSimple(map, prefix + "GmSSLId", this.GmSSLId);
            this.SetParamSimple(map, prefix + "UpstreamPolicy", this.UpstreamPolicy);
            this.SetParamArrayObj(map, prefix + "UpstreamRules.", this.UpstreamRules);
            this.SetParamSimple(map, prefix + "UseCase", this.UseCase);
            this.SetParamSimple(map, prefix + "Gzip", this.Gzip);
        }
    }
}

