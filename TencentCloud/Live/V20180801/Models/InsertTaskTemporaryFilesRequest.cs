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

namespace TencentCloud.Live.V20180801.Models
{
    using System.Collections.Generic;

    public class InsertTaskTemporaryFilesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 直播拉流任务 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// 插播文件列表，支持一次性插播多个文件，文件个数最大支持30个。可在轮播过程中追加新的插播文件。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemporaryFiles")]
        public string[] TemporaryFiles{ get; set; }

        /// <summary>
        /// 操作人名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operator")]
        public string Operator{ get; set; }

        /// <summary>
        /// 将文件插在当前轮播序列的指定位置后面。索引序列从1开始。默认为：0，表示播完当前文件立即播放插入文件。注意：索引不要超过当前总文件个数，否则按播完全部文件后再处理插播文件。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InsertAfterIndex")]
        public long? InsertAfterIndex{ get; set; }

        /// <summary>
        /// 用于多个文件插播在同一个轮播序号之后时，可指定队列顺序。
        /// 0 - 最高优先级队列。默认值。
        /// 1 - 中等优先级队列。
        /// 2 - 最低优先级队列。
        /// 场景示例：
        /// 比如当前播放第2个文件，多个新文件插播在第2个文件之后，播完第二个轮播文件之后，优先播放InsertPriorityType为0的插播队列中的文件，再播放InsertPriorityType为1的插播队列中的文件，最后播放InsertPriorityType为2的插播队列文件。
        /// 如果插播无队列优先级要求，则无需使用此参数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InsertPriorityType")]
        public long? InsertPriorityType{ get; set; }

        /// <summary>
        /// 插播上下文信息。由用户自定义传入。当播放到使用本此插播请求插入的文件时，在文件播放开始和文件播放结束的回调时，将此上下文信息通过创建任务携带的回调地址回调给用户。
        /// 注意：如果有关联每个插播文件的信息需要回调时，可将需要回调的信息自行拼接到插播文件URL上，通过回调信息中的URL进行读取使用。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InsertContext")]
        public string InsertContext{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamArraySimple(map, prefix + "TemporaryFiles.", this.TemporaryFiles);
            this.SetParamSimple(map, prefix + "Operator", this.Operator);
            this.SetParamSimple(map, prefix + "InsertAfterIndex", this.InsertAfterIndex);
            this.SetParamSimple(map, prefix + "InsertPriorityType", this.InsertPriorityType);
            this.SetParamSimple(map, prefix + "InsertContext", this.InsertContext);
        }
    }
}

