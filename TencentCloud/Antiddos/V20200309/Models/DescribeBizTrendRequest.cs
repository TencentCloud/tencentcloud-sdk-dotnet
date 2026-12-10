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

namespace TencentCloud.Antiddos.V20200309.Models
{
    using System.Collections.Generic;

    public class DescribeBizTrendRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 统计方式，可取值max, min, avg, sum, 如统计纬度是流量速率或包量速率，仅可取值max
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Statistics")]
        public string Statistics{ get; set; }

        /// <summary>
        /// DDoS防护子产品代号（bgpip表示高防IP）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Business")]
        public string Business{ get; set; }

        /// <summary>
        /// 统计周期，可取值60，300，1800，3600，21600，86400，单位秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Period")]
        public ulong? Period{ get; set; }

        /// <summary>
        /// 统计开始时间。 例：“2020-09-22 00:00:00”
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// 统计结束时间。 例：“2020-09-22 00:00:00”
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// 资源实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// 统计纬度，可取值connum, new_conn, inactive_conn, intraffic, outtraffic, inpkg, outpkg, qps
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricName")]
        public string MetricName{ get; set; }

        /// <summary>
        /// 统计纬度为qps时，可选特定域名查询
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// 协议及端口列表，协议可取值TCP, UDP, HTTP, HTTPS，仅统计纬度为连接数时有效
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtoInfo")]
        public ProtocolPort[] ProtoInfo{ get; set; }

        /// <summary>
        /// 业务类型：</br>
        /// port：端口业务
        /// domain：域名业务
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessType")]
        public string BusinessType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Statistics", this.Statistics);
            this.SetParamSimple(map, prefix + "Business", this.Business);
            this.SetParamSimple(map, prefix + "Period", this.Period);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "MetricName", this.MetricName);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamArrayObj(map, prefix + "ProtoInfo.", this.ProtoInfo);
            this.SetParamSimple(map, prefix + "BusinessType", this.BusinessType);
        }
    }
}

