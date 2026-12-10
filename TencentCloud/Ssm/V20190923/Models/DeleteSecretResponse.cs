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

namespace TencentCloud.Ssm.V20190923.Models
{
    using System.Collections.Generic;

    public class DeleteSecretResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>指定删除的凭据名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretName")]
        public string SecretName{ get; set; }

        /// <summary>
        /// <p>删除时间的 Unix 时间戳。</p><p>单位：秒</p><p>计划删除时为计划删除时间；同步立即删除时为请求处理时间；异步删除时为任务接收时间，SSM 删除任务状态可通过 FlowID 查询。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteTime")]
        public long? DeleteTime{ get; set; }

        /// <summary>
        /// <p>异步删除任务 ID</p><p>异步删除任务提交后返回，可用于调用 DescribeAsyncRequestInfo 查询 SSM 删除任务状态；同步删除和计划删除不返回此字段。云账号清理另行异步执行，SSM 任务成功不代表云账号已删除。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowID")]
        public long? FlowID{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SecretName", this.SecretName);
            this.SetParamSimple(map, prefix + "DeleteTime", this.DeleteTime);
            this.SetParamSimple(map, prefix + "FlowID", this.FlowID);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

