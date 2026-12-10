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

namespace TencentCloud.Bh.V20230418.Models
{
    using System.Collections.Generic;

    public class SearchTaskResultRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>搜索区间的开始时间，缺省时取结束时间前7天（含结束时间当日）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>搜索区间的结束时间。未指定时，默认取当前时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>运维任务ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperationId")]
        public string OperationId{ get; set; }

        /// <summary>
        /// <p>运维任务名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>用户名，长度不超过20</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// <p>姓名，长度不超过20</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealName")]
        public string RealName{ get; set; }

        /// <summary>
        /// <p>任务类型<br>1 手工运维任务<br>2 定时任务<br>3 账号推送任务</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskType")]
        public ulong?[] TaskType{ get; set; }

        /// <summary>
        /// <p>查询偏移</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// <p>分页的页内记录数，默认为20，最大200</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// <p>任务类别</p><p>枚举值：</p><ul><li>0： Linux 类型任务</li><li>1： Windows 类型任务</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Category")]
        public long?[] Category{ get; set; }

        /// <summary>
        /// <p>任务状态</p><p>枚举值：</p><ul><li>1： 执行中</li><li>2： 成功</li><li>3： 失败</li><li>4： 部分成功</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong?[] Status{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "OperationId", this.OperationId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamSimple(map, prefix + "RealName", this.RealName);
            this.SetParamArraySimple(map, prefix + "TaskType.", this.TaskType);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamArraySimple(map, prefix + "Category.", this.Category);
            this.SetParamArraySimple(map, prefix + "Status.", this.Status);
        }
    }
}

