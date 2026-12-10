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

namespace TencentCloud.Cdn.V20180606.Models
{
    using System.Collections.Generic;

    public class AddCdnDomainRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// 加速域名业务类型
        /// web：网页小文件
        /// download：下载大文件
        /// media：音视频点播
        /// hybrid:  动静加速
        /// dynamic:  动态加速
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceType")]
        public string ServiceType{ get; set; }

        /// <summary>
        /// 源站配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Origin")]
        public Origin Origin{ get; set; }

        /// <summary>
        /// 项目 ID，默认为 0，代表【默认项目】
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public long? ProjectId{ get; set; }

        /// <summary>
        /// IP 黑白名单配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpFilter")]
        public IpFilter IpFilter{ get; set; }

        /// <summary>
        /// IP 限频配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpFreqLimit")]
        public IpFreqLimit IpFreqLimit{ get; set; }

        /// <summary>
        /// 状态码缓存配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusCodeCache")]
        public StatusCodeCache StatusCodeCache{ get; set; }

        /// <summary>
        /// 智能压缩配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Compression")]
        public Compression Compression{ get; set; }

        /// <summary>
        /// 带宽封顶配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BandwidthAlert")]
        public BandwidthAlert BandwidthAlert{ get; set; }

        /// <summary>
        /// Range 回源配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RangeOriginPull")]
        public RangeOriginPull RangeOriginPull{ get; set; }

        /// <summary>
        /// 301/302 回源跟随配置。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FollowRedirect")]
        public FollowRedirect FollowRedirect{ get; set; }

        /// <summary>
        /// 错误码重定向配置（功能灰度中，尚未全量）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorPage")]
        public ErrorPage ErrorPage{ get; set; }

        /// <summary>
        /// 请求头部配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestHeader")]
        public RequestHeader RequestHeader{ get; set; }

        /// <summary>
        /// 响应头部配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResponseHeader")]
        public ResponseHeader ResponseHeader{ get; set; }

        /// <summary>
        /// 下载速度配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DownstreamCapping")]
        public DownstreamCapping DownstreamCapping{ get; set; }

        /// <summary>
        /// 节点缓存键配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheKey")]
        public CacheKey CacheKey{ get; set; }

        /// <summary>
        /// 头部缓存配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResponseHeaderCache")]
        public ResponseHeaderCache ResponseHeaderCache{ get; set; }

        /// <summary>
        /// 视频拖拽配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoSeek")]
        public VideoSeek VideoSeek{ get; set; }

        /// <summary>
        /// 缓存过期时间配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cache")]
        public Cache Cache{ get; set; }

        /// <summary>
        /// 跨国链路优化配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginPullOptimization")]
        public OriginPullOptimization OriginPullOptimization{ get; set; }

        /// <summary>
        /// Https 加速配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Https")]
        public Https Https{ get; set; }

        /// <summary>
        /// 时间戳防盗链配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Authentication")]
        public Authentication Authentication{ get; set; }

        /// <summary>
        /// SEO 优化配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Seo")]
        public Seo Seo{ get; set; }

        /// <summary>
        /// 访问协议强制跳转配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ForceRedirect")]
        public ForceRedirect ForceRedirect{ get; set; }

        /// <summary>
        /// Referer 防盗链配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Referer")]
        public Referer Referer{ get; set; }

        /// <summary>
        /// 浏览器缓存配置（功能灰度中，尚未全量）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxAge")]
        public MaxAge MaxAge{ get; set; }

        /// <summary>
        /// Ipv6 配置（功能灰度中，尚未全量）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ipv6")]
        public Ipv6 Ipv6{ get; set; }

        /// <summary>
        /// 地域属性特殊配置
        /// 适用于域名境内加速、境外加速配置不一致场景
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecificConfig")]
        public SpecificConfig SpecificConfig{ get; set; }

        /// <summary>
        /// 域名加速区域
        /// mainland：中国境内加速
        /// overseas：中国境外加速
        /// global：全球加速
        /// 使用中国境外加速、全球加速时，需要先开通中国境外加速服务
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Area")]
        public string Area{ get; set; }

        /// <summary>
        /// 回源超时配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginPullTimeout")]
        public OriginPullTimeout OriginPullTimeout{ get; set; }

        /// <summary>
        /// 标签配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tag")]
        public Tag[] Tag{ get; set; }

        /// <summary>
        /// Ipv6 访问配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ipv6Access")]
        public Ipv6Access Ipv6Access{ get; set; }

        /// <summary>
        /// 离线缓存
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OfflineCache")]
        public OfflineCache OfflineCache{ get; set; }

        /// <summary>
        /// Quic访问（收费服务，详见计费说明和产品文档）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Quic")]
        public Quic Quic{ get; set; }

        /// <summary>
        /// 回源S3私有鉴权
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AwsPrivateAccess")]
        public AwsPrivateAccess AwsPrivateAccess{ get; set; }

        /// <summary>
        /// 回源OSS私有鉴权
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OssPrivateAccess")]
        public OssPrivateAccess OssPrivateAccess{ get; set; }

        /// <summary>
        /// 华为云对象存储回源鉴权
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HwPrivateAccess")]
        public HwPrivateAccess HwPrivateAccess{ get; set; }

        /// <summary>
        /// 七牛云对象存储回源鉴权
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QnPrivateAccess")]
        public QnPrivateAccess QnPrivateAccess{ get; set; }

        /// <summary>
        /// 其他厂商对象存储回源鉴权
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OthersPrivateAccess")]
        public OthersPrivateAccess OthersPrivateAccess{ get; set; }

        /// <summary>
        /// HTTPS服务，默认开启（收费服务，详见计费说明和产品文档）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HttpsBilling")]
        public HttpsBilling HttpsBilling{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "ServiceType", this.ServiceType);
            this.SetParamObj(map, prefix + "Origin.", this.Origin);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamObj(map, prefix + "IpFilter.", this.IpFilter);
            this.SetParamObj(map, prefix + "IpFreqLimit.", this.IpFreqLimit);
            this.SetParamObj(map, prefix + "StatusCodeCache.", this.StatusCodeCache);
            this.SetParamObj(map, prefix + "Compression.", this.Compression);
            this.SetParamObj(map, prefix + "BandwidthAlert.", this.BandwidthAlert);
            this.SetParamObj(map, prefix + "RangeOriginPull.", this.RangeOriginPull);
            this.SetParamObj(map, prefix + "FollowRedirect.", this.FollowRedirect);
            this.SetParamObj(map, prefix + "ErrorPage.", this.ErrorPage);
            this.SetParamObj(map, prefix + "RequestHeader.", this.RequestHeader);
            this.SetParamObj(map, prefix + "ResponseHeader.", this.ResponseHeader);
            this.SetParamObj(map, prefix + "DownstreamCapping.", this.DownstreamCapping);
            this.SetParamObj(map, prefix + "CacheKey.", this.CacheKey);
            this.SetParamObj(map, prefix + "ResponseHeaderCache.", this.ResponseHeaderCache);
            this.SetParamObj(map, prefix + "VideoSeek.", this.VideoSeek);
            this.SetParamObj(map, prefix + "Cache.", this.Cache);
            this.SetParamObj(map, prefix + "OriginPullOptimization.", this.OriginPullOptimization);
            this.SetParamObj(map, prefix + "Https.", this.Https);
            this.SetParamObj(map, prefix + "Authentication.", this.Authentication);
            this.SetParamObj(map, prefix + "Seo.", this.Seo);
            this.SetParamObj(map, prefix + "ForceRedirect.", this.ForceRedirect);
            this.SetParamObj(map, prefix + "Referer.", this.Referer);
            this.SetParamObj(map, prefix + "MaxAge.", this.MaxAge);
            this.SetParamObj(map, prefix + "Ipv6.", this.Ipv6);
            this.SetParamObj(map, prefix + "SpecificConfig.", this.SpecificConfig);
            this.SetParamSimple(map, prefix + "Area", this.Area);
            this.SetParamObj(map, prefix + "OriginPullTimeout.", this.OriginPullTimeout);
            this.SetParamArrayObj(map, prefix + "Tag.", this.Tag);
            this.SetParamObj(map, prefix + "Ipv6Access.", this.Ipv6Access);
            this.SetParamObj(map, prefix + "OfflineCache.", this.OfflineCache);
            this.SetParamObj(map, prefix + "Quic.", this.Quic);
            this.SetParamObj(map, prefix + "AwsPrivateAccess.", this.AwsPrivateAccess);
            this.SetParamObj(map, prefix + "OssPrivateAccess.", this.OssPrivateAccess);
            this.SetParamObj(map, prefix + "HwPrivateAccess.", this.HwPrivateAccess);
            this.SetParamObj(map, prefix + "QnPrivateAccess.", this.QnPrivateAccess);
            this.SetParamObj(map, prefix + "OthersPrivateAccess.", this.OthersPrivateAccess);
            this.SetParamObj(map, prefix + "HttpsBilling.", this.HttpsBilling);
        }
    }
}

