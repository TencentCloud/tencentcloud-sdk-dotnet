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

    public class QueryHunyuan3DTaskResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>任务状态</p><p>枚举值：</p><ul><li>WAIT： 已排队，等待执行</li><li>RUN： 正在执行</li><li>DONE： 已成功完成，ResultFile3Ds 有值</li><li>FAIL： 已失败，ErrorCode / ErrorMessage 有值</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>任务进度百分比，范围 0 至 100。WAIT 排队阶段可能不返回；RUN 为当前进度；DONE 固定为 100；FAIL 时可能为 0。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Progress")]
        public ulong? Progress{ get; set; }

        /// <summary>
        /// <p>仅 Status=FAIL 时有值，字符串错误码（如 InternalError.ModelInference）。任务执行失败使用平铺 ErrorCode / ErrorMessage，不使用 Response.Error。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorCode")]
        public string ErrorCode{ get; set; }

        /// <summary>
        /// <p>仅 Status=FAIL 时有值，详细失败文案。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorMessage")]
        public string ErrorMessage{ get; set; }

        /// <summary>
        /// <p>仅 Status=DONE 时有值，产物文件列表。可能包含 GLB、OBJ、OBJ_ZIP；Submit 指定 ResultFormat=FBX 时额外包含 FBX；纯几何模型通常只返回 GLB。传了 StoreCosParam 时 URL 会改写为转存后的 COS URL。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultFile3Ds")]
        public File3D[] ResultFile3Ds{ get; set; }

        /// <summary>
        /// <p>任务 ID（与 SubmitHunyuan3DTask 返回的 TaskId 一致）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// <p>任务类型</p><p>枚举值：</p><ul><li>text_to_3d： 文生3D</li><li>image_to_3d： 图生3D</li><li>multiview_to_3d： 多视图生3D</li><li>mesh_to_texture： 网格生纹理</li><li>mesh_to_geometry： 网格生几何</li></ul><p>按 Submit 输入推导，优先级 MeshUrl &gt; MultiViewImages &gt; ImageUrl &gt; Prompt：MeshUrl 对应 mesh_to_texture / mesh_to_geometry，MultiViewImages 对应 multiview_to_3d，ImageUrl 对应 image_to_3d，Prompt 对应 text_to_3d。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskType")]
        public string TaskType{ get; set; }

        /// <summary>
        /// <p>文生场景下输入的 Prompt；非文生场景不返回。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Prompt")]
        public string Prompt{ get; set; }

        /// <summary>
        /// <p>单图场景下输入的图片 URL（ImageUrl）；非单图场景不返回。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RefImage")]
        public string RefImage{ get; set; }

        /// <summary>
        /// <p>多视角场景下输入的图片列表（结构同 Submit 的 MultiViewImages）；非多视角场景不返回。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MultiViewImages")]
        public ViewImage[] MultiViewImages{ get; set; }

        /// <summary>
        /// <p>任务创建时间，UTC RFC3339 格式（如 2026-09-15T03:56:40Z）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>任务更新时间，UTC RFC3339 格式（如 2026-09-15T04:00:14Z）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>提交任务的目标面数回显；未传时按 500000 回显。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FaceCount")]
        public ulong? FaceCount{ get; set; }

        /// <summary>
        /// <p>实际生效的生成类型（未传时为 Normal；传了 MeshUrl 时强制为 Texture）。</p><p>枚举值：</p><ul><li>Normal： 生成完整 3D 资产（几何 + 纹理）</li><li>Geometry： 只生成几何体（无纹理，输出速度更快）</li><li>Texture： 只生成纹理（需要传 MeshUrl）</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GenerateType")]
        public string GenerateType{ get; set; }

        /// <summary>
        /// <p>仅任务处于本地排队且尚未下发时返回；数值越小越靠前，0 表示队首、即将被调度。未返回表示任务已下发或位置未知（可稍后重试查询）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueuePosition")]
        public long? QueuePosition{ get; set; }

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
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Progress", this.Progress);
            this.SetParamSimple(map, prefix + "ErrorCode", this.ErrorCode);
            this.SetParamSimple(map, prefix + "ErrorMessage", this.ErrorMessage);
            this.SetParamArrayObj(map, prefix + "ResultFile3Ds.", this.ResultFile3Ds);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "TaskType", this.TaskType);
            this.SetParamSimple(map, prefix + "Prompt", this.Prompt);
            this.SetParamSimple(map, prefix + "RefImage", this.RefImage);
            this.SetParamArrayObj(map, prefix + "MultiViewImages.", this.MultiViewImages);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "FaceCount", this.FaceCount);
            this.SetParamSimple(map, prefix + "GenerateType", this.GenerateType);
            this.SetParamSimple(map, prefix + "QueuePosition", this.QueuePosition);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

