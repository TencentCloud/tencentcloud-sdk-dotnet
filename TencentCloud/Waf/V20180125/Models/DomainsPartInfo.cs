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

    public class DomainsPartInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>域名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// <p>域名唯一ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainId")]
        public string DomainId{ get; set; }

        /// <summary>
        /// <p>域名所属实例唯一ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>域名所属实例类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Edition")]
        public string Edition{ get; set; }

        /// <summary>
        /// <p>域名所属实例名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>证书</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cert")]
        public string Cert{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>更新时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// <p>规则引擎和AI引擎防护模式联合状态。<br>1:初始状态,规则引擎拦截&amp;&amp;AI引擎未操作开关状态<br>10：规则引擎观察&amp;&amp;AI引擎关闭模式<br>11：规则引擎观察&amp;&amp;AI引擎观察模式<br>12：规则引擎观察&amp;&amp;AI引擎拦截模式<br>20：规则引擎拦截&amp;&amp;AI引擎关闭模式<br>21：规则引擎拦截&amp;&amp;AI引擎观察模式<br>22：规则引擎拦截&amp;&amp;AI引擎拦截模式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Engine")]
        public ulong? Engine{ get; set; }

        /// <summary>
        /// <p>是否开启HTTP强制跳转到HTTPS。<br>0：不强制跳转<br>1：开启强制跳转</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HttpsRewrite")]
        public ulong? HttpsRewrite{ get; set; }

        /// <summary>
        /// <p>HTTPS回源端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HttpsUpstreamPort")]
        public string HttpsUpstreamPort{ get; set; }

        /// <summary>
        /// <p>waf前是否部署有七层代理服务。<br>0：没有部署代理服务<br>1：有部署代理服务，waf将使用XFF获取客户端IP<br>2：有部署代理服务，waf将使用remote_addr获取客户端IP<br>3：有部署代理服务，waf将使用ip_headers中的自定义header获取客户端IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCdn")]
        public ulong? IsCdn{ get; set; }

        /// <summary>
        /// <p>是否开启灰度。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsGray")]
        [System.Obsolete]
        public ulong? IsGray{ get; set; }

        /// <summary>
        /// <p>是否开启HTTP2，需要开启HTTPS协议支持。<br>0：关闭<br>1：开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsHttp2")]
        public ulong? IsHttp2{ get; set; }

        /// <summary>
        /// <p>是否开启WebSocket支持。<br>0：关闭<br>1：开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsWebsocket")]
        public ulong? IsWebsocket{ get; set; }

        /// <summary>
        /// <p>回源负载均衡策略。<br>0：轮询<br>1：IP hash<br>2：加权轮询</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalance")]
        public ulong? LoadBalance{ get; set; }

        /// <summary>
        /// <p>防护模式。<br>0：观察模式<br>1：拦截模式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public ulong? Mode{ get; set; }

        /// <summary>
        /// <p>自有证书的私钥</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateKey")]
        public string PrivateKey{ get; set; }

        /// <summary>
        /// <p>CertType为2时，需要填充此参数，表示腾讯云SSL平台托管的证书id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SSLId")]
        public string SSLId{ get; set; }

        /// <summary>
        /// <p>域名回源时的回源域名。UpstreamType为1时，需要填充此字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamDomain")]
        public string UpstreamDomain{ get; set; }

        /// <summary>
        /// <p>回源类型。<br>0：通过IP回源<br>1：通过域名回源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamType")]
        public ulong? UpstreamType{ get; set; }

        /// <summary>
        /// <p>IP回源时的回源IP列表。UpstreamType为0时，需要填充此字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcList")]
        public string[] SrcList{ get; set; }

        /// <summary>
        /// <p>域名端口配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ports")]
        public PortInfo[] Ports{ get; set; }

        /// <summary>
        /// <p>证书类型。<br>0：仅配置HTTP监听端口，没有证书<br>1：证书来源为自有证书<br>2：证书来源为托管证书</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertType")]
        public ulong? CertType{ get; set; }

        /// <summary>
        /// <p>服务配置有HTTPS端口时，HTTPS的回源协议。<br>http：使用http协议回源，和HttpsUpstreamPort配合使用<br>https：使用https协议回源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamScheme")]
        public string UpstreamScheme{ get; set; }

        /// <summary>
        /// <p>日志包是否开启。<br>0：关闭<br>1：开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cls")]
        public ulong? Cls{ get; set; }

        /// <summary>
        /// <p>接入Cname，SaaS型域名使用此Cname进行接入</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cname")]
        public string Cname{ get; set; }

        /// <summary>
        /// <p>DNSSEC CNAME 地址。客户开启 DNSSEC CNAME 校验后，将业务域名 CNAME 到该地址即可接入。开关关闭、非 SaaS CNAME 接入或无法映射时为空字符串。<br>默认值：&quot;&quot;</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DnssecCname")]
        public string DnssecCname{ get; set; }

        /// <summary>
        /// <p>是否开启长连接。<br>0： 短连接<br>1： 长连接</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsKeepAlive")]
        public ulong? IsKeepAlive{ get; set; }

        /// <summary>
        /// <p>是否开启主动健康检测。<br>0：不开启<br>1：开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActiveCheck")]
        public ulong? ActiveCheck{ get; set; }

        /// <summary>
        /// <p>TLS版本信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TLSVersion")]
        public long? TLSVersion{ get; set; }

        /// <summary>
        /// <p>自定义的加密套件列表。CipherTemplate为3时需要填此字段，表示自定义的加密套件，值通过DescribeCiphersDetail接口获取。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ciphers")]
        public long?[] Ciphers{ get; set; }

        /// <summary>
        /// <p>加密套件模板。<br>0：不支持选择，使用默认模板<br>1：通用型模板<br>2：安全型模板<br>3：自定义模板</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CipherTemplate")]
        public long? CipherTemplate{ get; set; }

        /// <summary>
        /// <p>WAF与源站的连接超时，默认10s。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyConnectTimeout")]
        public long? ProxyConnectTimeout{ get; set; }

        /// <summary>
        /// <p>WAF与源站的读超时时间，默认300s。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyReadTimeout")]
        public long? ProxyReadTimeout{ get; set; }

        /// <summary>
        /// <p>WAF与源站的写超时时间，默认300s。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxySendTimeout")]
        public long? ProxySendTimeout{ get; set; }

        /// <summary>
        /// <p>WAF回源时的SNI类型。<br>0：关闭SNI，不配置client_hello中的server_name<br>1：开启SNI，client_hello中的server_name为防护域名<br>2：开启SNI，SNI为域名回源时的源站域名<br>3：开启SNI，SNI为自定义域名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SniType")]
        public long? SniType{ get; set; }

        /// <summary>
        /// <p>SniType为3时，需要填此参数，表示自定义的SNI；</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SniHost")]
        public string SniHost{ get; set; }

        /// <summary>
        /// <p>回源IP权重</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Weights")]
        public string[] Weights{ get; set; }

        /// <summary>
        /// <p>IsCdn=3时，表示自定义header</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpHeaders")]
        public string[] IpHeaders{ get; set; }

        /// <summary>
        /// <p>是否开启XFF重置。<br>0：关闭<br>1：开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("XFFReset")]
        public long? XFFReset{ get; set; }

        /// <summary>
        /// <p>域名备注信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Note")]
        public string Note{ get; set; }

        /// <summary>
        /// <p>自定义回源Host。默认为空字符串，表示使用防护域名作为回源Host。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamHost")]
        public string UpstreamHost{ get; set; }

        /// <summary>
        /// <p>防护规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public string Level{ get; set; }

        /// <summary>
        /// <p>是否开启缓存 0-关闭 1-开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyBuffer")]
        public long? ProxyBuffer{ get; set; }

        /// <summary>
        /// <p>国密选项。0：不开启国密 1：在原有TLS选项的基础上追加支持国密 2：开启国密并仅支持国密客户端访问</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GmType")]
        public long? GmType{ get; set; }

        /// <summary>
        /// <p>国密证书类型。0：无国密证书 1：证书来源为自有国密证书 2：证书来源为托管国密证书</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GmCertType")]
        public long? GmCertType{ get; set; }

        /// <summary>
        /// <p>GmCertType为1时，需要填充此参数，表示自有国密证书的证书链</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GmCert")]
        public string GmCert{ get; set; }

        /// <summary>
        /// <p>GmCertType为1时，需要填充此参数，表示自有国密证书的私钥</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GmPrivateKey")]
        public string GmPrivateKey{ get; set; }

        /// <summary>
        /// <p>GmCertType为1时，需要填充此参数，表示自有国密证书的加密证书</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GmEncCert")]
        public string GmEncCert{ get; set; }

        /// <summary>
        /// <p>GmCertType为1时，需要填充此参数，表示自有国密证书的加密证书的私钥</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GmEncPrivateKey")]
        public string GmEncPrivateKey{ get; set; }

        /// <summary>
        /// <p>GmCertType为2时，需要填充此参数，表示腾讯云SSL平台托管的证书id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GmSSLId")]
        public string GmSSLId{ get; set; }

        /// <summary>
        /// <p>域名标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Labels")]
        public string[] Labels{ get; set; }

        /// <summary>
        /// <p>拨测状态。 0: 禁用拨测, 1: 启用拨测</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProbeStatus")]
        public long? ProbeStatus{ get; set; }

        /// <summary>
        /// <p>回源策略。<br>0：负载均衡回源<br>1：分流回源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamPolicy")]
        public long? UpstreamPolicy{ get; set; }

        /// <summary>
        /// <p>分流回源策略</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamRules")]
        public UpstreamRule[] UpstreamRules{ get; set; }

        /// <summary>
        /// <p>业务场景。0：默认值，表示常规业务场景 1：大模型业务场景</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseCase")]
        public long? UseCase{ get; set; }

        /// <summary>
        /// <p>gzip开关。0：关闭 1：默认值，打开。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gzip")]
        public long? Gzip{ get; set; }

        /// <summary>
        /// <p>SAAS型WAF域名状态：<br>-2：配置下发失败<br>-1：配置下发中<br>0：DNS解析中<br>1：无DNS解析记录，请接入WAF<br>10：DNS解析未知，域名启用了代理<br>11：DNS解析异常，使用A记录接入WAF IP<br>200：检测源站不可达<br>220：源站不支持长连接<br>311：证书过期<br>312：证书即将过期<br>310：证书异常<br>316：备案异常<br>5：WAF回源已变更<br>负载均衡型WAF域名LB监听器状态：<br>0：操作成功<br>4：正在绑定LB<br>6：正在解绑LB<br>7：解绑LB失败<br>8：绑定LB失败<br>10：内部错误</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("State")]
        public long? State{ get; set; }

        /// <summary>
        /// <p>saaswaf独享ip状态，0是关闭状态，1是开启状态，2是开启中</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateVipStatus")]
        public long? PrivateVipStatus{ get; set; }

        /// <summary>
        /// <p>标签结构体</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagInfos")]
        public TagInfo[] TagInfos{ get; set; }

        /// <summary>
        /// <p>ipv6开启状态</p><p>枚举值：</p><ul><li>1： ipv6开关打开</li><li>0： ipv6开关关闭</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ipv6Status")]
        public long? Ipv6Status{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "DomainId", this.DomainId);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Edition", this.Edition);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "Cert", this.Cert);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamSimple(map, prefix + "Engine", this.Engine);
            this.SetParamSimple(map, prefix + "HttpsRewrite", this.HttpsRewrite);
            this.SetParamSimple(map, prefix + "HttpsUpstreamPort", this.HttpsUpstreamPort);
            this.SetParamSimple(map, prefix + "IsCdn", this.IsCdn);
            this.SetParamSimple(map, prefix + "IsGray", this.IsGray);
            this.SetParamSimple(map, prefix + "IsHttp2", this.IsHttp2);
            this.SetParamSimple(map, prefix + "IsWebsocket", this.IsWebsocket);
            this.SetParamSimple(map, prefix + "LoadBalance", this.LoadBalance);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamSimple(map, prefix + "PrivateKey", this.PrivateKey);
            this.SetParamSimple(map, prefix + "SSLId", this.SSLId);
            this.SetParamSimple(map, prefix + "UpstreamDomain", this.UpstreamDomain);
            this.SetParamSimple(map, prefix + "UpstreamType", this.UpstreamType);
            this.SetParamArraySimple(map, prefix + "SrcList.", this.SrcList);
            this.SetParamArrayObj(map, prefix + "Ports.", this.Ports);
            this.SetParamSimple(map, prefix + "CertType", this.CertType);
            this.SetParamSimple(map, prefix + "UpstreamScheme", this.UpstreamScheme);
            this.SetParamSimple(map, prefix + "Cls", this.Cls);
            this.SetParamSimple(map, prefix + "Cname", this.Cname);
            this.SetParamSimple(map, prefix + "DnssecCname", this.DnssecCname);
            this.SetParamSimple(map, prefix + "IsKeepAlive", this.IsKeepAlive);
            this.SetParamSimple(map, prefix + "ActiveCheck", this.ActiveCheck);
            this.SetParamSimple(map, prefix + "TLSVersion", this.TLSVersion);
            this.SetParamArraySimple(map, prefix + "Ciphers.", this.Ciphers);
            this.SetParamSimple(map, prefix + "CipherTemplate", this.CipherTemplate);
            this.SetParamSimple(map, prefix + "ProxyConnectTimeout", this.ProxyConnectTimeout);
            this.SetParamSimple(map, prefix + "ProxyReadTimeout", this.ProxyReadTimeout);
            this.SetParamSimple(map, prefix + "ProxySendTimeout", this.ProxySendTimeout);
            this.SetParamSimple(map, prefix + "SniType", this.SniType);
            this.SetParamSimple(map, prefix + "SniHost", this.SniHost);
            this.SetParamArraySimple(map, prefix + "Weights.", this.Weights);
            this.SetParamArraySimple(map, prefix + "IpHeaders.", this.IpHeaders);
            this.SetParamSimple(map, prefix + "XFFReset", this.XFFReset);
            this.SetParamSimple(map, prefix + "Note", this.Note);
            this.SetParamSimple(map, prefix + "UpstreamHost", this.UpstreamHost);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "ProxyBuffer", this.ProxyBuffer);
            this.SetParamSimple(map, prefix + "GmType", this.GmType);
            this.SetParamSimple(map, prefix + "GmCertType", this.GmCertType);
            this.SetParamSimple(map, prefix + "GmCert", this.GmCert);
            this.SetParamSimple(map, prefix + "GmPrivateKey", this.GmPrivateKey);
            this.SetParamSimple(map, prefix + "GmEncCert", this.GmEncCert);
            this.SetParamSimple(map, prefix + "GmEncPrivateKey", this.GmEncPrivateKey);
            this.SetParamSimple(map, prefix + "GmSSLId", this.GmSSLId);
            this.SetParamArraySimple(map, prefix + "Labels.", this.Labels);
            this.SetParamSimple(map, prefix + "ProbeStatus", this.ProbeStatus);
            this.SetParamSimple(map, prefix + "UpstreamPolicy", this.UpstreamPolicy);
            this.SetParamArrayObj(map, prefix + "UpstreamRules.", this.UpstreamRules);
            this.SetParamSimple(map, prefix + "UseCase", this.UseCase);
            this.SetParamSimple(map, prefix + "Gzip", this.Gzip);
            this.SetParamSimple(map, prefix + "State", this.State);
            this.SetParamSimple(map, prefix + "PrivateVipStatus", this.PrivateVipStatus);
            this.SetParamArrayObj(map, prefix + "TagInfos.", this.TagInfos);
            this.SetParamSimple(map, prefix + "Ipv6Status", this.Ipv6Status);
        }
    }
}

