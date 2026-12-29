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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class KongUpstreamInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>负载均衡算法，默认为 round-robin，还支持 least-connections、consistent-hashing</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Algorithm")]
        public string Algorithm{ get; set; }

        /// <summary>
        /// <p>一致性哈希依据。取值 ip、header、cookie。仅 Algorithm 为 consistent-hashing 时有效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HashOn")]
        public string HashOn{ get; set; }

        /// <summary>
        /// <p>HashOn 为 header 时的请求 Header 名称，字符为数字、大小写字母、下划线和连字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HashOnHeader")]
        public string HashOnHeader{ get; set; }

        /// <summary>
        /// <p>HashOn 为 cookie 时的 Cookie 名称，字符为数字、大小写字母、下划线和连字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HashOnCookie")]
        public string HashOnCookie{ get; set; }

        /// <summary>
        /// <p>HashOn 为 cookie 时的 Cookie 路径。不传时为 /，必须以 / 开头</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HashOnCookiePath")]
        public string HashOnCookiePath{ get; set; }

        /// <summary>
        /// <p>一致性哈希的槽位数，范围 10 到 2147483647。仅 Algorithm 为 consistent-hashing 时有效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Slots")]
        public long? Slots{ get; set; }

        /// <summary>
        /// <p>CVM弹性伸缩组端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoScalingCvmPort")]
        public ulong? AutoScalingCvmPort{ get; set; }

        /// <summary>
        /// <p>CVM 弹性伸缩组 ID，仅 UpstreamType 为 IPList 时有效。可通过弹性伸缩控制台或 DescribeAutoScalingGroups 获取，且伸缩组 VPC 须与网关 VPC 一致。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoScalingGroupID")]
        public string AutoScalingGroupID{ get; set; }

        /// <summary>
        /// <p>CVM弹性伸缩组生命周期挂钩状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoScalingHookStatus")]
        public string AutoScalingHookStatus{ get; set; }

        /// <summary>
        /// <p>CVM弹性伸缩组使用的CVM TAT命令状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoScalingTatCmdStatus")]
        public string AutoScalingTatCmdStatus{ get; set; }

        /// <summary>
        /// <p>upstream健康状态HEALTHY（健康）, UNHEALTHY（异常）, HEALTHCHECKS_OFF（未开启）和NONE（不支持健康检查）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthStatus")]
        public string HealthStatus{ get; set; }

        /// <summary>
        /// <p>IP或域名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Host")]
        public string Host{ get; set; }

        /// <summary>
        /// <p>命名空间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// <p>端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public long? Port{ get; set; }

        /// <summary>
        /// <p>精确的服务来源类型，新建服务来源时候传入的类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealSourceType")]
        public string RealSourceType{ get; set; }

        /// <summary>
        /// <p>云函数是否开启CAM鉴权，不填时默认为开启(true)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScfCamAuthEnable")]
        public bool? ScfCamAuthEnable{ get; set; }

        /// <summary>
        /// <p>云函数是否开启Base64编码，默认为false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScfIsBase64Encoded")]
        public bool? ScfIsBase64Encoded{ get; set; }

        /// <summary>
        /// <p>云函数是否开启响应集成，默认为false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScfIsIntegratedResponse")]
        public bool? ScfIsIntegratedResponse{ get; set; }

        /// <summary>
        /// <p>SCF函数名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScfLambdaName")]
        public string ScfLambdaName{ get; set; }

        /// <summary>
        /// <p>SCF函数版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScfLambdaQualifier")]
        public string ScfLambdaQualifier{ get; set; }

        /// <summary>
        /// <p>SCF函数命名空间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScfNamespace")]
        public string ScfNamespace{ get; set; }

        /// <summary>
        /// <p>SCF函数类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScfType")]
        public string ScfType{ get; set; }

        /// <summary>
        /// <p>服务（注册中心或Kubernetes中的服务）名字</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceName")]
        public string ServiceName{ get; set; }

        /// <summary>
        /// <p>冷启动时间，单位秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SlowStart")]
        public long? SlowStart{ get; set; }

        /// <summary>
        /// <p>服务来源 ID。可通过 DescribeNativeGatewayServiceSources（查询网关服务来源实例列表）获取，或在控制台查看。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceID")]
        public string SourceID{ get; set; }

        /// <summary>
        /// <p>服务来源的名字</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceName")]
        public string SourceName{ get; set; }

        /// <summary>
        /// <p>服务来源类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceType")]
        public string SourceType{ get; set; }

        /// <summary>
        /// <p>服务后端类型是IPList时提供</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Targets")]
        public KongTarget[] Targets{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Algorithm", this.Algorithm);
            this.SetParamSimple(map, prefix + "HashOn", this.HashOn);
            this.SetParamSimple(map, prefix + "HashOnHeader", this.HashOnHeader);
            this.SetParamSimple(map, prefix + "HashOnCookie", this.HashOnCookie);
            this.SetParamSimple(map, prefix + "HashOnCookiePath", this.HashOnCookiePath);
            this.SetParamSimple(map, prefix + "Slots", this.Slots);
            this.SetParamSimple(map, prefix + "AutoScalingCvmPort", this.AutoScalingCvmPort);
            this.SetParamSimple(map, prefix + "AutoScalingGroupID", this.AutoScalingGroupID);
            this.SetParamSimple(map, prefix + "AutoScalingHookStatus", this.AutoScalingHookStatus);
            this.SetParamSimple(map, prefix + "AutoScalingTatCmdStatus", this.AutoScalingTatCmdStatus);
            this.SetParamSimple(map, prefix + "HealthStatus", this.HealthStatus);
            this.SetParamSimple(map, prefix + "Host", this.Host);
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "RealSourceType", this.RealSourceType);
            this.SetParamSimple(map, prefix + "ScfCamAuthEnable", this.ScfCamAuthEnable);
            this.SetParamSimple(map, prefix + "ScfIsBase64Encoded", this.ScfIsBase64Encoded);
            this.SetParamSimple(map, prefix + "ScfIsIntegratedResponse", this.ScfIsIntegratedResponse);
            this.SetParamSimple(map, prefix + "ScfLambdaName", this.ScfLambdaName);
            this.SetParamSimple(map, prefix + "ScfLambdaQualifier", this.ScfLambdaQualifier);
            this.SetParamSimple(map, prefix + "ScfNamespace", this.ScfNamespace);
            this.SetParamSimple(map, prefix + "ScfType", this.ScfType);
            this.SetParamSimple(map, prefix + "ServiceName", this.ServiceName);
            this.SetParamSimple(map, prefix + "SlowStart", this.SlowStart);
            this.SetParamSimple(map, prefix + "SourceID", this.SourceID);
            this.SetParamSimple(map, prefix + "SourceName", this.SourceName);
            this.SetParamSimple(map, prefix + "SourceType", this.SourceType);
            this.SetParamArrayObj(map, prefix + "Targets.", this.Targets);
        }
    }
}

