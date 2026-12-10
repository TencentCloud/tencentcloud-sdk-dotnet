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

namespace TencentCloud.Mqtt.V20240516.Models
{
    using System.Collections.Generic;

    public class CreateHttpAuthenticatorRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 腾讯云MQTT实例ID，从 [DescribeInstanceList](https://cloud.tencent.com/document/api/1778/111029)接口或控制台获得。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// jwks服务地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Endpoint")]
        public string Endpoint{ get; set; }

        /// <summary>
        /// 最大并发连接数，默认8，范围：1-10
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Concurrency")]
        public long? Concurrency{ get; set; }

        /// <summary>
        /// 网络请求方法 GET 或 POST，默认POST
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Method")]
        public string Method{ get; set; }

        /// <summary>
        /// 认证器是否开启：open-启用；close-关闭，默认open-启用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 说明，最多支持128个字符。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// 连接超时时间，单位：秒，范围：1-30
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectTimeout")]
        public long? ConnectTimeout{ get; set; }

        /// <summary>
        /// 请求超时时间，单位：秒，范围：1-30
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadTimeout")]
        public long? ReadTimeout{ get; set; }

        /// <summary>
        /// 转发请求header
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Header")]
        public HeaderItem[] Header{ get; set; }

        /// <summary>
        /// 转发请求body
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Body")]
        public BodyItem[] Body{ get; set; }

        /// <summary>
        /// 连接UserProperty作为Header转发，默认false
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IncludingUserProperties")]
        public bool? IncludingUserProperties{ get; set; }

        /// <summary>
        /// vpcsvcId
        /// HTTP认证需要通过vpc网络访问时需要配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcSvcId")]
        public string VpcSvcId{ get; set; }

        /// <summary>
        /// 网络连接类型
        /// vpc：vpc网络
        /// public：公网
        /// 通过vpc网络连接需要设置VpcSvcId参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkType")]
        public string NetworkType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Endpoint", this.Endpoint);
            this.SetParamSimple(map, prefix + "Concurrency", this.Concurrency);
            this.SetParamSimple(map, prefix + "Method", this.Method);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "ConnectTimeout", this.ConnectTimeout);
            this.SetParamSimple(map, prefix + "ReadTimeout", this.ReadTimeout);
            this.SetParamArrayObj(map, prefix + "Header.", this.Header);
            this.SetParamArrayObj(map, prefix + "Body.", this.Body);
            this.SetParamSimple(map, prefix + "IncludingUserProperties", this.IncludingUserProperties);
            this.SetParamSimple(map, prefix + "VpcSvcId", this.VpcSvcId);
            this.SetParamSimple(map, prefix + "NetworkType", this.NetworkType);
        }
    }
}

