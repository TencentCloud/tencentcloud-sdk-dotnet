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

    public class PostCKafkaFlowInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 投递流唯一ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowId")]
        public long? FlowId{ get; set; }

        /// <summary>
        /// 1-访问日志 2-攻击日志
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogType")]
        public long? LogType{ get; set; }

        /// <summary>
        /// 状态 0-为关闭 1-为启用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// CKafka所在区域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CKafkaRegion")]
        public string CKafkaRegion{ get; set; }

        /// <summary>
        /// CKafka实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CKafkaID")]
        public string CKafkaID{ get; set; }

        /// <summary>
        /// ckafka地址信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Brokers")]
        public string Brokers{ get; set; }

        /// <summary>
        /// ckafka版本号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public string Version{ get; set; }

        /// <summary>
        /// 主题名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Topic")]
        public string Topic{ get; set; }

        /// <summary>
        /// 压缩算法，支持gzip 和 lz4
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Compression")]
        public string Compression{ get; set; }

        /// <summary>
        /// 是否支持SASL,0-关闭，1-开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SASLEnable")]
        public long? SASLEnable{ get; set; }

        /// <summary>
        /// SASL用户名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SASLUser")]
        public string SASLUser{ get; set; }

        /// <summary>
        /// SALS密码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SASLPassword")]
        public string SASLPassword{ get; set; }

        /// <summary>
        /// 描述信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }

        /// <summary>
        /// 1-外网TGW，2-支撑环境，默认为支撑环境
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VipType")]
        public long? VipType{ get; set; }

        /// <summary>
        /// 配置状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WriteConfig")]
        public FieldWriteConfig WriteConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FlowId", this.FlowId);
            this.SetParamSimple(map, prefix + "LogType", this.LogType);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CKafkaRegion", this.CKafkaRegion);
            this.SetParamSimple(map, prefix + "CKafkaID", this.CKafkaID);
            this.SetParamSimple(map, prefix + "Brokers", this.Brokers);
            this.SetParamSimple(map, prefix + "Version", this.Version);
            this.SetParamSimple(map, prefix + "Topic", this.Topic);
            this.SetParamSimple(map, prefix + "Compression", this.Compression);
            this.SetParamSimple(map, prefix + "SASLEnable", this.SASLEnable);
            this.SetParamSimple(map, prefix + "SASLUser", this.SASLUser);
            this.SetParamSimple(map, prefix + "SASLPassword", this.SASLPassword);
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamSimple(map, prefix + "VipType", this.VipType);
            this.SetParamObj(map, prefix + "WriteConfig.", this.WriteConfig);
        }
    }
}

