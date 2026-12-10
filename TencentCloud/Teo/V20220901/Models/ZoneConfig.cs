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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class ZoneConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>智能加速配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmartRouting")]
        public SmartRoutingParameters SmartRouting{ get; set; }

        /// <summary>
        /// <p>缓存过期时间配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cache")]
        public CacheConfigParameters Cache{ get; set; }

        /// <summary>
        /// <p>浏览器缓存配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxAge")]
        public MaxAgeParameters MaxAge{ get; set; }

        /// <summary>
        /// <p>节点缓存键配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheKey")]
        public CacheKeyConfigParameters CacheKey{ get; set; }

        /// <summary>
        /// <p>缓存预刷新配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CachePrefresh")]
        public CachePrefreshParameters CachePrefresh{ get; set; }

        /// <summary>
        /// <p>离线缓存配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OfflineCache")]
        public OfflineCacheParameters OfflineCache{ get; set; }

        /// <summary>
        /// <p>智能压缩配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Compression")]
        public CompressionParameters Compression{ get; set; }

        /// <summary>
        /// <p>访问协议强制 HTTPS 跳转配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ForceRedirectHTTPS")]
        public ForceRedirectHTTPSParameters ForceRedirectHTTPS{ get; set; }

        /// <summary>
        /// <p>HSTS 相关配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HSTS")]
        public HSTSParameters HSTS{ get; set; }

        /// <summary>
        /// <p>TLS 相关配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TLSConfig")]
        public TLSConfigParameters TLSConfig{ get; set; }

        /// <summary>
        /// <p>OCSP 装订配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OCSPStapling")]
        public OCSPStaplingParameters OCSPStapling{ get; set; }

        /// <summary>
        /// <p>HTTP2 相关配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HTTP2")]
        public HTTP2Parameters HTTP2{ get; set; }

        /// <summary>
        /// <p>QUIC 访问配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QUIC")]
        public QUICParameters QUIC{ get; set; }

        /// <summary>
        /// <p>HTTP2 回源配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamHTTP2")]
        public UpstreamHTTP2Parameters UpstreamHTTP2{ get; set; }

        /// <summary>
        /// <p>IPv6 访问配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IPv6")]
        public IPv6Parameters IPv6{ get; set; }

        /// <summary>
        /// <p>WebSocket 配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebSocket")]
        public WebSocketParameters WebSocket{ get; set; }

        /// <summary>
        /// <p>POST 请求传输配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PostMaxSize")]
        public PostMaxSizeParameters PostMaxSize{ get; set; }

        /// <summary>
        /// <p>客户端 IP 回源请求头配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientIPHeader")]
        public ClientIPHeaderParameters ClientIPHeader{ get; set; }

        /// <summary>
        /// <p>回源时是否携带客户端 IP 所属地域信息的配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientIPCountry")]
        public ClientIPCountryParameters ClientIPCountry{ get; set; }

        /// <summary>
        /// <p>gRPC 协议支持配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Grpc")]
        public GrpcParameters Grpc{ get; set; }

        /// <summary>
        /// <p>网络错误日志记录配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkErrorLogging")]
        public NetworkErrorLoggingParameters NetworkErrorLogging{ get; set; }

        /// <summary>
        /// <p>中国大陆加速优化配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccelerateMainland")]
        public AccelerateMainlandParameters AccelerateMainland{ get; set; }

        /// <summary>
        /// <p>标准 Debug 配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StandardDebug")]
        public StandardDebugParameters StandardDebug{ get; set; }

        /// <summary>
        /// <p>URL 规范化配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("URLNormalization")]
        public URLNormalizationParameters URLNormalization{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "SmartRouting.", this.SmartRouting);
            this.SetParamObj(map, prefix + "Cache.", this.Cache);
            this.SetParamObj(map, prefix + "MaxAge.", this.MaxAge);
            this.SetParamObj(map, prefix + "CacheKey.", this.CacheKey);
            this.SetParamObj(map, prefix + "CachePrefresh.", this.CachePrefresh);
            this.SetParamObj(map, prefix + "OfflineCache.", this.OfflineCache);
            this.SetParamObj(map, prefix + "Compression.", this.Compression);
            this.SetParamObj(map, prefix + "ForceRedirectHTTPS.", this.ForceRedirectHTTPS);
            this.SetParamObj(map, prefix + "HSTS.", this.HSTS);
            this.SetParamObj(map, prefix + "TLSConfig.", this.TLSConfig);
            this.SetParamObj(map, prefix + "OCSPStapling.", this.OCSPStapling);
            this.SetParamObj(map, prefix + "HTTP2.", this.HTTP2);
            this.SetParamObj(map, prefix + "QUIC.", this.QUIC);
            this.SetParamObj(map, prefix + "UpstreamHTTP2.", this.UpstreamHTTP2);
            this.SetParamObj(map, prefix + "IPv6.", this.IPv6);
            this.SetParamObj(map, prefix + "WebSocket.", this.WebSocket);
            this.SetParamObj(map, prefix + "PostMaxSize.", this.PostMaxSize);
            this.SetParamObj(map, prefix + "ClientIPHeader.", this.ClientIPHeader);
            this.SetParamObj(map, prefix + "ClientIPCountry.", this.ClientIPCountry);
            this.SetParamObj(map, prefix + "Grpc.", this.Grpc);
            this.SetParamObj(map, prefix + "NetworkErrorLogging.", this.NetworkErrorLogging);
            this.SetParamObj(map, prefix + "AccelerateMainland.", this.AccelerateMainland);
            this.SetParamObj(map, prefix + "StandardDebug.", this.StandardDebug);
            this.SetParamObj(map, prefix + "URLNormalization.", this.URLNormalization);
        }
    }
}

