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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class CreateVideoRedrawTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>输入待转绘视频url信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Input")]
        public VideoRedrawInput Input{ get; set; }

        /// <summary>
        /// <p>用户cos信息，用于保存生成结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosInfo")]
        public VideoRedrawCosInfo CosInfo{ get; set; }

        /// <summary>
        /// <p>ai转绘任务信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskInfo")]
        public VideoRedrawTaskInfo TaskInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Input.", this.Input);
            this.SetParamObj(map, prefix + "CosInfo.", this.CosInfo);
            this.SetParamObj(map, prefix + "TaskInfo.", this.TaskInfo);
        }
    }
}

