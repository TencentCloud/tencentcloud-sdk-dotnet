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

    public class InferenceProbe : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>探针检查类型。</p><p>枚举值：</p><ul><li>HTTPGet： HTTP GET 方式检查；</li><li>TCPSocket： TCP 套接字方式检查；</li><li>GRPC： GRPC 方式检查。</li></ul><p>默认值：HTTPGet</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProbeType")]
        public string ProbeType{ get; set; }

        /// <summary>
        /// <p>HTTP GET 请求检查配置。</p><p>入参限制：<code>ProbeType</code> 取值为 <code>HTTPGet</code> 时必填。</p><p> 探测    HTTP 响应状态码大于等于 200 且小于 400 时判定为健康。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HTTPGet")]
        public InferenceProbeHTTPGetConfig HTTPGet{ get; set; }

        /// <summary>
        /// <p>TCP 套接字检查配置。</p><p>入参限制：<code>ProbeType</code> 取值为 <code>TCPSocket</code> 时必填。</p><p>探测成功建立 TCP 连接即视为健康。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TCPSocket")]
        public InferenceProbeTCPSocketConfig TCPSocket{ get; set; }

        /// <summary>
        /// <p>GRPC 检查配置。</p><p>入参限制：<code>ProbeType</code> 取值为 <code>GRPC</code> 时必填。</p><p>调用 gRPC 健康检查接口，响应的 <code>status</code> 为 <code>SERVING</code> 视为健康。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GRPC")]
        public InferenceProbeGRPCConfig GRPC{ get; set; }

        /// <summary>
        /// <p>初始延迟时间。</p><p>取值范围：[0, 600]</p><p>单位：秒</p><p>默认值：0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InitialDelaySeconds")]
        public long? InitialDelaySeconds{ get; set; }

        /// <summary>
        /// <p>探测时间间隔。</p><p>取值范围：[1, 120]</p><p>单位：秒</p><p>默认值：10</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeriodSeconds")]
        public long? PeriodSeconds{ get; set; }

        /// <summary>
        /// <p>探测超时时间</p><p>取值范围：[1, 120]</p><p>单位：秒</p><p>默认值：1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeoutSeconds")]
        public long? TimeoutSeconds{ get; set; }

        /// <summary>
        /// <p>探测成功阈值。</p><p>取值范围：[1, 120]</p><p>单位：次</p><p>默认值：1</p><p>启动探针和存活探针取值固定为 1 。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SuccessThreshold")]
        public long? SuccessThreshold{ get; set; }

        /// <summary>
        /// <p>探测失败阈值。</p><p>取值范围：[1, 120]</p><p>单位：次</p><p>默认值：3</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailureThreshold")]
        public long? FailureThreshold{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProbeType", this.ProbeType);
            this.SetParamObj(map, prefix + "HTTPGet.", this.HTTPGet);
            this.SetParamObj(map, prefix + "TCPSocket.", this.TCPSocket);
            this.SetParamObj(map, prefix + "GRPC.", this.GRPC);
            this.SetParamSimple(map, prefix + "InitialDelaySeconds", this.InitialDelaySeconds);
            this.SetParamSimple(map, prefix + "PeriodSeconds", this.PeriodSeconds);
            this.SetParamSimple(map, prefix + "TimeoutSeconds", this.TimeoutSeconds);
            this.SetParamSimple(map, prefix + "SuccessThreshold", this.SuccessThreshold);
            this.SetParamSimple(map, prefix + "FailureThreshold", this.FailureThreshold);
        }
    }
}

