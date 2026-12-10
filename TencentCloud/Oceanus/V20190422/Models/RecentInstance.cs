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

namespace TencentCloud.Oceanus.V20190422.Models
{
    using System.Collections.Generic;

    public class RecentInstance : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobInstanceId")]
        public long? JobInstanceId{ get; set; }

        /// <summary>
        /// <p>状态</p><p>枚举值：</p><ul><li>1： 创建</li><li>2： 运行中</li><li>3： 部署中</li><li>4： 完成</li><li>5： 故障</li><li>6： 停止</li><li>-1： 历史</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>开始时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>结束时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StopTime")]
        public string StopTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "JobInstanceId", this.JobInstanceId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "StopTime", this.StopTime);
        }
    }
}

