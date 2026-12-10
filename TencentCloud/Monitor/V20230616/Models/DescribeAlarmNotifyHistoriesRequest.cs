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

namespace TencentCloud.Monitor.V20230616.Models
{
    using System.Collections.Generic;

    public class DescribeAlarmNotifyHistoriesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>监控类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MonitorType")]
        public string MonitorType{ get; set; }

        /// <summary>
        /// <p>起始时间点，unix秒级时间戳</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryBaseTime")]
        public long? QueryBaseTime{ get; set; }

        /// <summary>
        /// <p>从 QueryBaseTime 开始，需要查询往前多久的时间，单位秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryBeforeSeconds")]
        public long? QueryBeforeSeconds{ get; set; }

        /// <summary>
        /// <p>分页参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageParams")]
        public PageByNoParams PageParams{ get; set; }

        /// <summary>
        /// <p>当监控类型为 MT_QCE 时候需要填写，归属的命名空间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// <p>当监控类型为 MT_QCE 时候需要填写， 告警策略类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// <p>查询某个策略的通知历史</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyId")]
        public string PolicyId{ get; set; }

        /// <summary>
        /// <p>详情页展示所需id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotifyId")]
        public string NotifyId{ get; set; }

        /// <summary>
        /// <p>通知渠道多选。按渠道过滤通知历史，多个取值之间为或关系。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelNames")]
        public string[] ChannelNames{ get; set; }

        /// <summary>
        /// <p>告警策略多选。按策略 ID 精确过滤通知历史，多个 ID 之间为或关系。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyIds")]
        public string[] PolicyIds{ get; set; }

        /// <summary>
        /// <p>字符串数组。每项为告警策略 ID，形如 policy- 开头。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoticeIds")]
        public string[] NoticeIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MonitorType", this.MonitorType);
            this.SetParamSimple(map, prefix + "QueryBaseTime", this.QueryBaseTime);
            this.SetParamSimple(map, prefix + "QueryBeforeSeconds", this.QueryBeforeSeconds);
            this.SetParamObj(map, prefix + "PageParams.", this.PageParams);
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "PolicyId", this.PolicyId);
            this.SetParamSimple(map, prefix + "NotifyId", this.NotifyId);
            this.SetParamArraySimple(map, prefix + "ChannelNames.", this.ChannelNames);
            this.SetParamArraySimple(map, prefix + "PolicyIds.", this.PolicyIds);
            this.SetParamArraySimple(map, prefix + "NoticeIds.", this.NoticeIds);
        }
    }
}

