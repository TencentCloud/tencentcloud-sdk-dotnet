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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class ClsLogInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 日志时间，单位 ms
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Time")]
        public long? Time{ get; set; }

        /// <summary>
        /// 日志主题 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicId")]
        public string TopicId{ get; set; }

        /// <summary>
        /// 日志主题名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicName")]
        public string TopicName{ get; set; }

        /// <summary>
        /// 日志来源 IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }

        /// <summary>
        /// 日志文件名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileName")]
        public string FileName{ get; set; }

        /// <summary>
        /// 日志上报请求包的 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PkgId")]
        public string PkgId{ get; set; }

        /// <summary>
        /// 请求包内日志的 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PkgLogId")]
        public string PkgLogId{ get; set; }

        /// <summary>
        /// 符合检索条件的关键词，用于高亮
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighLights")]
        public ClsHighLightItem[] HighLights{ get; set; }

        /// <summary>
        /// 日志内容的 Json 序列化字符串
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogJson")]
        public string LogJson{ get; set; }

        /// <summary>
        /// 日志来源主机名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostName")]
        public string HostName{ get; set; }

        /// <summary>
        /// 原始日志（仅在日志创建索引异常时有值）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RawLog")]
        public string RawLog{ get; set; }

        /// <summary>
        /// 日志创建索引异常原因（仅在日志创建索引异常时有值）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IndexStatus")]
        public string IndexStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Time", this.Time);
            this.SetParamSimple(map, prefix + "TopicId", this.TopicId);
            this.SetParamSimple(map, prefix + "TopicName", this.TopicName);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "FileName", this.FileName);
            this.SetParamSimple(map, prefix + "PkgId", this.PkgId);
            this.SetParamSimple(map, prefix + "PkgLogId", this.PkgLogId);
            this.SetParamArrayObj(map, prefix + "HighLights.", this.HighLights);
            this.SetParamSimple(map, prefix + "LogJson", this.LogJson);
            this.SetParamSimple(map, prefix + "HostName", this.HostName);
            this.SetParamSimple(map, prefix + "RawLog", this.RawLog);
            this.SetParamSimple(map, prefix + "IndexStatus", this.IndexStatus);
        }
    }
}

