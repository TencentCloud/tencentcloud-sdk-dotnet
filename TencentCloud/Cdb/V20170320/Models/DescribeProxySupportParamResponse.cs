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

namespace TencentCloud.Cdb.V20170320.Models
{
    using System.Collections.Generic;

    public class DescribeProxySupportParamResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 支持最大代理版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyVersion")]
        public string ProxyVersion{ get; set; }

        /// <summary>
        /// 是否支持连接池
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportPool")]
        public bool? SupportPool{ get; set; }

        /// <summary>
        /// 连接池最小值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PoolMin")]
        public ulong? PoolMin{ get; set; }

        /// <summary>
        /// 连接池最大值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PoolMax")]
        public ulong? PoolMax{ get; set; }

        /// <summary>
        /// 是否支持事务拆分
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportTransSplit")]
        public bool? SupportTransSplit{ get; set; }

        /// <summary>
        /// 支持连接池的最小代理版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportPoolMinVersion")]
        public string SupportPoolMinVersion{ get; set; }

        /// <summary>
        /// 支持事务拆分的最小代理版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportTransSplitMinVersion")]
        public string SupportTransSplitMinVersion{ get; set; }

        /// <summary>
        /// 是否支持设置只读
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportReadOnly")]
        public bool? SupportReadOnly{ get; set; }

        /// <summary>
        /// 是否自动均衡负载
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportAutoLoadBalance")]
        public bool? SupportAutoLoadBalance{ get; set; }

        /// <summary>
        /// 是否支持接入模式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportAccessMode")]
        public bool? SupportAccessMode{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProxyVersion", this.ProxyVersion);
            this.SetParamSimple(map, prefix + "SupportPool", this.SupportPool);
            this.SetParamSimple(map, prefix + "PoolMin", this.PoolMin);
            this.SetParamSimple(map, prefix + "PoolMax", this.PoolMax);
            this.SetParamSimple(map, prefix + "SupportTransSplit", this.SupportTransSplit);
            this.SetParamSimple(map, prefix + "SupportPoolMinVersion", this.SupportPoolMinVersion);
            this.SetParamSimple(map, prefix + "SupportTransSplitMinVersion", this.SupportTransSplitMinVersion);
            this.SetParamSimple(map, prefix + "SupportReadOnly", this.SupportReadOnly);
            this.SetParamSimple(map, prefix + "SupportAutoLoadBalance", this.SupportAutoLoadBalance);
            this.SetParamSimple(map, prefix + "SupportAccessMode", this.SupportAccessMode);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

