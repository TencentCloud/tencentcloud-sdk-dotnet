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

namespace TencentCloud.Cat.V20180409.Models
{
    using System.Collections.Generic;

    public class DescribeProbeTasksRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>任务 ID  列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskIDs")]
        public string[] TaskIDs{ get; set; }

        /// <summary>
        /// <p>任务名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskName")]
        public string TaskName{ get; set; }

        /// <summary>
        /// <p>拨测目标</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetAddress")]
        public string TargetAddress{ get; set; }

        /// <summary>
        /// <p>任务状态列表</p><li>1 = 创建中</li><li> 2 = 运行中 </li><li> 3 = 运行异常 </li><li> 4 = 暂停中 </li><li> 5 = 暂停异常 </li><li> 6 = 任务暂停 </li><li> 7 = 任务删除中 </li><li> 8 = 任务删除异常 </li><li> 9 = 任务删除</li><li> 10 = 定时任务暂停中 </li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskStatus")]
        public long?[] TaskStatus{ get; set; }

        /// <summary>
        /// <p>偏移量，默认为0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// <p>返回数量，默认为20，最大值为100</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// <p>付费模式</p><li>1 = 试用版本</li><li> 2 = 付费版本 </li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayMode")]
        public long? PayMode{ get; set; }

        /// <summary>
        /// <p>订单状态</p><li>1 = 正常</li><li> 2 = 欠费 </li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderState")]
        public long? OrderState{ get; set; }

        /// <summary>
        /// <p>拨测类型</p><li>1 = 页面浏览</li><li> 2 =文件上传 </li><li> 3 = 文件下载</li><li> 4 = 端口性能 </li><li> 5 = 网络质量 </li><li> 6 =流媒体 </li><p>即使拨测只支持页面浏览，网络质量，文件下载</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskType")]
        public long?[] TaskType{ get; set; }

        /// <summary>
        /// <p>节点类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskCategory")]
        public long?[] TaskCategory{ get; set; }

        /// <summary>
        /// <p>排序的列</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderBy")]
        public string OrderBy{ get; set; }

        /// <summary>
        /// <p>是否正序</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ascend")]
        public bool? Ascend{ get; set; }

        /// <summary>
        /// <p>资源标签值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagFilters")]
        public KeyValuePair[] TagFilters{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "TaskIDs.", this.TaskIDs);
            this.SetParamSimple(map, prefix + "TaskName", this.TaskName);
            this.SetParamSimple(map, prefix + "TargetAddress", this.TargetAddress);
            this.SetParamArraySimple(map, prefix + "TaskStatus.", this.TaskStatus);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "PayMode", this.PayMode);
            this.SetParamSimple(map, prefix + "OrderState", this.OrderState);
            this.SetParamArraySimple(map, prefix + "TaskType.", this.TaskType);
            this.SetParamArraySimple(map, prefix + "TaskCategory.", this.TaskCategory);
            this.SetParamSimple(map, prefix + "OrderBy", this.OrderBy);
            this.SetParamSimple(map, prefix + "Ascend", this.Ascend);
            this.SetParamArrayObj(map, prefix + "TagFilters.", this.TagFilters);
        }
    }
}

