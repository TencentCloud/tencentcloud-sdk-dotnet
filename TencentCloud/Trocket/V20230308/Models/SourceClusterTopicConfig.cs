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

namespace TencentCloud.Trocket.V20230308.Models
{
    using System.Collections.Generic;

    public class SourceClusterTopicConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 主题名称，可在[DescribeMigratingTopicList](https://cloud.tencent.com/document/api/1493/118007)接口返回的[MigratingTopic](https://cloud.tencent.com/document/api/1493/96031#MigratingTopic)数据结构中获得。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicName")]
        public string TopicName{ get; set; }

        /// <summary>
        /// 主题类型，
        /// 5.x版本
        /// UNSPECIFIED 未指定
        /// NORMAL 普通消息
        /// FIFO 顺序消息
        /// DELAY 延迟消息
        /// TRANSACTION 事务消息
        /// 
        /// 4.x版本
        /// Normal 普通消息
        /// PartitionedOrder 分区顺序消息
        /// Transaction 事务消息
        /// DelayScheduled 延时消息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicType")]
        public string TopicType{ get; set; }

        /// <summary>
        /// 队列数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueueNum")]
        public long? QueueNum{ get; set; }

        /// <summary>
        /// 备注信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// 是否已导入，作为入参时无效
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Imported")]
        public bool? Imported{ get; set; }

        /// <summary>
        /// 命名空间，仅4.x集群有效
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// 导入状态，
        /// Unknown 未知，
        /// AlreadyExists 已存在，
        /// Success 成功，
        /// Failure 失败
        /// 
        /// 仅作为出参可用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImportStatus")]
        public string ImportStatus{ get; set; }

        /// <summary>
        /// 4.x的命名空间，出参使用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NamespaceV4")]
        public string NamespaceV4{ get; set; }

        /// <summary>
        /// 4.x的主题名，出参使用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicNameV4")]
        public string TopicNameV4{ get; set; }

        /// <summary>
        /// 4.x的完整命名空间，出参使用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FullNamespaceV4")]
        public string FullNamespaceV4{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TopicName", this.TopicName);
            this.SetParamSimple(map, prefix + "TopicType", this.TopicType);
            this.SetParamSimple(map, prefix + "QueueNum", this.QueueNum);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "Imported", this.Imported);
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamSimple(map, prefix + "ImportStatus", this.ImportStatus);
            this.SetParamSimple(map, prefix + "NamespaceV4", this.NamespaceV4);
            this.SetParamSimple(map, prefix + "TopicNameV4", this.TopicNameV4);
            this.SetParamSimple(map, prefix + "FullNamespaceV4", this.FullNamespaceV4);
        }
    }
}

