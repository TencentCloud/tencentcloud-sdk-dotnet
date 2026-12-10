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

namespace TencentCloud.Ess.V20201111.Models
{
    using System.Collections.Generic;

    public class ApproverInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>在指定签署方时，可选择企业B端或个人C端等不同的参与者类型，可选类型如下: </p><p><strong>0</strong>：企业</p><p> <strong>1</strong>：个人</p><p> <strong>3</strong>：企业“授权签”注：<code>类型为3（企业“授权签”）时，此接口会默认完成该签署方的签署。“授权签”仅进行盖章操作，不能“授权签”名。</code>  <font color="red">后续会下掉此种类型，请迁移到8或9</font></p><p> <strong>7</strong>: 个人“授权签”，适用于个人“授权签”场景。注: <code>个人“授权签”场景为白名单功能，使用前请联系对接的客户经理沟通。</code> <font color="red">后续会下掉此种类型，请迁移到10</font></p><p><strong>8</strong>：本方企业 PIN 码授权，注：<code>使用前需先完成员工PIN码授权</code> </p><p><strong>9</strong>：他方企业 PIN 码授权，注：<code>使用前需先完成合作方企业PIN码授权</code></p><p> <strong>10</strong>: 个人 PIN 码授权，适用于个人“授权签”场景。注: <code>个人“授权签”场景为白名单功能，使用前请联系对接的客户经理沟通。</code></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproverType")]
        public long? ApproverType{ get; set; }

        /// <summary>
        /// <p>签署方经办人的姓名。<br>经办人的姓名将用于身份认证和电子签名，请确保填写的姓名为签署方的真实姓名，而非昵称等代名。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproverName")]
        public string ApproverName{ get; set; }

        /// <summary>
        /// <p>签署方经办人手机号码， 支持中国大陆手机号11位数字(无需加+86前缀或其他字符)。<br>请确认手机号所有方为此合同签署方。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproverMobile")]
        public string ApproverMobile{ get; set; }

        /// <summary>
        /// <p>组织机构名称。<br>请确认该名称与企业营业执照中注册的名称一致。<br>如果名称中包含英文括号()，请使用中文括号（）代替。<br>如果签署方是企业签署方(approverType = 0 或者 approverType = 3)， 则企业名称必填。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrganizationName")]
        public string OrganizationName{ get; set; }

        /// <summary>
        /// <p>【在用文件发起合同场景下才有效，模板发起场景下需要在模板中配置】合同中的该名签署方的签署控件列表，列表中可支持下列多种签署控件,控件的详细定义参考开发者中心的Component结构体</p><ul><li> 个人签名/印章</li><li> 企业印章</li><li> 骑缝章等签署控件</li></ul><p><img src="https://qcloudimg.tencent-cloud.cn/raw/91757a7f9188ccf3057a4a8979cf3f93.png" alt="image"></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignComponents")]
        public Component[] SignComponents{ get; set; }

        /// <summary>
        /// <p>签署方经办人的证件类型，支持以下类型，样式可以参考<a href="https://qian.tencent.com/developers/partner/id_card_support/" target="_blank">常见个人证件类型介绍</a><br>&lt;ul&gt;<li>ID_CARD 中国大陆居民身份证  (默认值)</li></p><li>HONGKONG_AND_MACAO 港澳居民来往内地通行证</li><li>HONGKONG_MACAO_AND_TAIWAN 港澳台居民居住证(格式同居民身份证)</li><p>注:  港澳居民来往内地通行证 和  港澳台居民居住证 类型的签署人<b>至少要过一次大陆的海关</b>才能使用。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproverIdCardType")]
        public string ApproverIdCardType{ get; set; }

        /// <summary>
        /// <p>签署方经办人的证件号码，应符合以下规则</p><ul><li>中国大陆居民身份证号码应为18位字符串，由数字和大写字母X组成（如存在X，请大写）。</li><li>中国港澳居民来往内地通行证号码共11位。第1位为字母，“H”字头签发给中国香港居民，“M”字头签发给中国澳门居民；第2位至第11位为数字。</li><li>中国港澳台居民居住证号码编码规则与中国大陆身份证相同，应为18位字符串。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproverIdCardNumber")]
        public string ApproverIdCardNumber{ get; set; }

        /// <summary>
        /// <p>通知签署方经办人的方式,  有以下途径:</p><ul><li>  **SMS**  :  (默认)短信</li><li>  **EMAIL**  :  邮箱</li><li>  **ALL**  :  短信+邮箱</li><li>   **NONE**   : 不通知</li></ul><p>注意：<br><code>如果使用的是通过文件发起合同（CreateFlowByFiles），NotifyType必须 是 sms 才会发送短信</code></p><p>枚举值：</p><ul><li>SMS： 短信通知</li><li>EMAIL： 邮件通知</li><li>ALL： 短信+邮件通知</li><li>NONE： 不做任何形式的通知</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotifyType")]
        public string NotifyType{ get; set; }

        /// <summary>
        /// <p>收据场景设置签署人角色类型, 可以设置如下<b>类型</b>:</p><ul><li> **1**  :收款人</li><li>   **2**   :开具人</li><li>   **3** :见证人</li></ul>注: <code>收据场景为白名单功能，使用前请联系对接的客户经理沟通。</code>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproverRole")]
        public long? ApproverRole{ get; set; }

        /// <summary>
        /// <p>可以自定义签署人角色名：收款人、开具人、见证人等，长度不能超过20，只能由中文、字母、数字和下划线组成。</p><p>注: <code>如果是用模板发起, 优先使用此处上传的, 如果不传则用模板的配置的</code></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproverRoleName")]
        public string ApproverRoleName{ get; set; }

        /// <summary>
        /// <p><font color="red">【已不再使用】</font>签署意愿确认渠道，默认为WEIXINAPP:人脸识别</p><p>注: 该字段已不再使用, 请用ApproverSignTypes签署人签署合同时的认证方式代替, 新客户可请用ApproverSignTypes来设置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VerifyChannel")]
        public string[] VerifyChannel{ get; set; }

        /// <summary>
        /// <p>签署方在签署合同之前，需要强制阅读合同的时长，可指定为3秒至300秒之间的任意值。</p><p>若未指定阅读时间，则会按照合同页数大小计算阅读时间，计算规则如下：</p><ul><li>合同页数少于等于2页，阅读时间为3秒；</li><li>合同页数为3到5页，阅读时间为5秒；</li><li>合同页数大于等于6页，阅读时间为10秒。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreReadTime")]
        public long? PreReadTime{ get; set; }

        /// <summary>
        /// <p>签署人userId，仅支持本企业的员工userid， 可在控制台组织管理处获得</p><p>注：<br>如果传进来的<font color="red">UserId已经实名， 则忽略ApproverName，ApproverIdCardType，ApproverIdCardNumber，ApproverMobile这四个入参</font>（会用此UserId实名的身份证和登录的手机号覆盖）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserId")]
        public string UserId{ get; set; }

        /// <summary>
        /// <p>在企微场景下使用，需设置参数为<strong>WEWORKAPP</strong>，以表明合同来源于企微。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproverSource")]
        public string ApproverSource{ get; set; }

        /// <summary>
        /// <p>在企业微信场景下，表明该合同流程为或签，其最大长度为64位字符串。<br>所有参与或签的人员均需具备该标识。<br>注意，在合同中，不同的或签参与人必须保证其CustomApproverTag唯一。<br>如果或签签署人为本方企业微信参与人，则需要指定ApproverSource参数为WEWORKAPP。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomApproverTag")]
        public string CustomApproverTag{ get; set; }

        /// <summary>
        /// <p>可以控制签署方在签署合同时能否进行某些操作，例如拒签、转交他人等。<br>详细操作可以参考开发者中心的ApproverOption结构体。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproverOption")]
        public ApproverOption ApproverOption{ get; set; }

        /// <summary>
        /// <p>【在用文件发起合同场景下才有效，模板发起场景下需要在模板中配置】指定个人签署方查看合同的校验方式,可以传值如下:</p><ul><li>  **1**   : （默认）人脸识别,人脸识别后才能合同内容</li><li>  **2**  : 手机号验证, 用户手机号和参与方手机号(ApproverMobile)相同即可查看合同内容（当手写签名方式为OCR_ESIGN时，该校验方式无效，因为这种签名方式依赖实名认证）</li></ul>注: <ul><li>如果合同流程设置ApproverVerifyType查看合同的校验方式,    则忽略此签署人的查看合同的校验方式</li><li>此字段可传多个校验方式</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproverVerifyTypes")]
        public long?[] ApproverVerifyTypes{ get; set; }

        /// <summary>
        /// <p>【在用文件发起合同场景下才有效，模板发起场景下需要在模板中配置】您可以指定签署方签署合同的认证校验方式，可传递以下值：</p><ul><li>**1**：人脸认证，需进行人脸识别成功后才能签署合同；</li><li>**2**：签署密码，需输入与用户在腾讯电子签设置的密码一致才能校验成功进行合同签署；</li><li>**3**：运营商三要素，需到运营商处比对手机号实名信息（名字、手机号、证件号）校验一致才能成功进行合同签署。（如果是港澳台客户，建议不要选择这个）</li><li>**5**：设备指纹识别，需要对比手机机主预留的指纹信息，校验一致才能成功进行合同签署。（iOS系统暂不支持该校验方式）</li><li>**6**：设备面容识别，需要对比手机机主预留的人脸信息，校验一致才能成功进行合同签署。（Android系统暂不支持该校验方式）</li>  <li>**7**：视频双录认证，签署时需通过「语音问答或点头确认」完成签署意愿核身，并同步进行人脸核身与视频录制，校验一致且意愿确认通  过后方可签署合同。<font color="red">该方式不能与其他认证校验方式同时选择</font></li></ul><p>默认为：<br>1(人脸认证 ),2(签署密码),3(运营商三要素),5(设备指纹识别),6(设备面容识别)</p><p>注：</p><ol><li>用<font color="red">模板创建合同场景</font>, 签署人的认证方式需要在配置模板的时候指定, <font color="red">在创建合同重新指定无效</font></li><li>运营商三要素认证方式对手机号运营商及前缀有限制,可以参考<a href="https://qian.tencent.com/developers/company/mobile_support">运营商支持列表类</a>得到具体的支持说明</li><li>校验方式不允许只包含<font color="red">设备指纹识别</font>和<font color="red">设备面容识别</font>，至少需要再增加一种其他校验方式。</li><li><font color="red">设备指纹识别</font>和<font color="red">设备面容识别</font>只支持小程序使用，其他端暂不支持。</li><li><font color="red">视频双录认证(7) 不可与其他认证校验方式同时选择</font>：若 ApproverSignTypes 中同时传入 7 与 1/2/3/5/6任意值，接口将返回错误「视频双录认证不可与其他认证方式同时选择」。</li><li><font color="red">视频双录认证(7) 仅支持个人签署方</font>（ApproverType=1）：企业签署方(0)、个人授权签(7)、个人PIN码签(10) 指定该方式将被拒绝。</li><li>指定视频双录认证(7) 时，需同时通过 <font color="red">Intention</font> 字段配置视频核身意图（见下方 Intention<br>字段说明）；<font color="red">未传 Intention 不会报错</font>，系统将自动补充默认的问答配置；</li></ol>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproverSignTypes")]
        public long?[] ApproverSignTypes{ get; set; }

        /// <summary>
        /// <p>此签署人（员工或者个人）签署前，是否需要发起方企业审批，取值如下：<ul><li><strong>false</strong>：（默认）不需要审批，直接签署。</li><li><strong>true</strong>：需要走审批流程。当到对应参与人签署时，会阻塞其签署操作，等待企业内部审批完成。</li></ul>企业可以通过CreateFlowSignReview审批接口通知腾讯电子签平台企业内部审批结果<ul><li>如果企业通知腾讯电子签平台审核通过，签署方可继续签署动作。</li><li>如果企业通知腾讯电子签平台审核未通过，平台将继续阻塞签署方的签署动作，直到企业通知平台审核通过。</li></ul>注：<code>此功能可用于与发起方企业内部的审批流程进行关联，支持手动、“授权签”合同</code><img src="https://qcloudimg.tencent-cloud.cn/raw/b14d5188ed0229d1401e74a9a49cab6d.png" alt="image"></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproverNeedSignReview")]
        public bool? ApproverNeedSignReview{ get; set; }

        /// <summary>
        /// <p>【在用文件发起合同场景下才有效】<br>在调用<a href="https://qian.tencent.com/developers/companyApis/startFlows/CreateFlowByFiles">用PDF文件创建签署流程</a>创建合同时,如果设置了外层参数SignBeanTag=1(允许签署过程中添加签署控件),则可通过此参数明确规定合同所使用的签署控件类型（骑缝章、普通章法人章等）和具体的印章（印章ID或者印章类型）或签名方式。</p><p>注：<a href="https://qian.tencent.com/developers/company/sign_bean_tag">参考文档和使用示例</a></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddSignComponentsLimits")]
        public ComponentLimit[] AddSignComponentsLimits{ get; set; }

        /// <summary>
        /// <p>签署须知：支持传入富文本，最长字数：500个中文字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignInstructionContent")]
        public string SignInstructionContent{ get; set; }

        /// <summary>
        /// <p>签署人的签署截止时间，格式为Unix标准时间戳（秒）</p><p>注: <code>若不设置此参数，则默认使用合同的截止时间，此参数暂不支持合同组子合同</code></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Deadline")]
        public long? Deadline{ get; set; }

        /// <summary>
        /// <p>【在用文件发起合同场景下才有效，模板发起场景下需要在模板中配置】签署人在合同中的填写控件列表，列表中可支持下列多种填写控件，控件的详细定义参考开发者中心的Component结构体</p><ul><li>单行文本控件</li><li>多行文本控件</li><li>勾选框控件</li><li>数字控件</li><li>图片控件</li></ul><p>具体使用说明可参考<a href="https://qian.tencent.cn/developers/company/createFlowByFiles/#指定签署方填写控件">为签署方指定填写控件</a></p><p>注：<code>此参数仅在通过文件发起合同或者合同组时生效</code></p><p><img src="https://qcloudimg.tencent-cloud.cn/raw/e004195ee4cb98a7f9bc12eb4a0a0b77.png" alt="image"></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Components")]
        public Component[] Components{ get; set; }

        /// <summary>
        /// <p>进入签署流程的限制，目前支持以下选项：</p><ul><li> <b>空值（默认）</b> :无限制，可在任何场景进入签署流程。</li><li> <b>link</b> :选择此选项后，将无法通过控制台或电子签小程序列表进入填写或签署操作，仅可预览合同。填写或签署流程只能通过短信或发起方提供的专用链接进行。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignEndpoints")]
        public string[] SignEndpoints{ get; set; }

        /// <summary>
        /// <p>快速注册相关信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegisterInfo")]
        public RegisterInfo RegisterInfo{ get; set; }

        /// <summary>
        /// <p>是否不保存联系人<br>默认 false 保存联系人  true 不保存联系人</p><p>设置这个参数为保存联系人的时候,他方企业签署人会被保存进发起人的联系人中。<br>联系人查看可登录<a href="https://test.qian.tencent.cn/console/">电子签控制台</a> 进行查看。<br>如下图位置：<br><img src="https://qcloudimg.tencent-cloud.cn/raw/fb8a22cd615d24c21acfa0e37e2cd873.png" alt=""></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotSaveContact")]
        public bool? NotSaveContact{ get; set; }

        /// <summary>
        /// <p>客户指定的邮箱信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproverEmail")]
        public string ApproverEmail{ get; set; }

        /// <summary>
        /// <h2>PinCode计算规则</h2>  <p>当使用 PIN 码授权签进行身份验证时，需要按以下规则生成 <code>PinCode</code>。</p>  <h3 id="计算公式">计算公式</h3>  <pre><code class="language-text">PinCode = HMAC_SHA256(SHA256(PIN 码)，合同名称) </code></pre>  <p>示例： PinCode = HMAC_SHA256(SHA256("v0ZIwH8lRDLsWRHJWJT7PR05FoXdl4S2")，"给张三的入职合同")</p>  <table> <thead> <tr> <th>参数</th> <th>说明</th> </tr> </thead>  <tbody> <tr> <td><strong>PIN 码</strong></td> <td>企业员工、他方(合作方)企业、个人授权的 PIN 码</td> </tr>  <tr> <td><strong>合同名称</strong></td> <td>签署流程名称，即FlowName，<font color="#FF0000">需去除合同名称前后空格后再进行计算</font></td> </tr>   </tbody> </table>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PinCode")]
        public string PinCode{ get; set; }

        /// <summary>
        /// <p>用于指定签署方签署合同的证书等级，<font color="red">仅个人签署方有效</font>。可传递以下值：<br>  <ul><li><strong>BASIC</strong>：基础级（默认）；</li><br>  <li><strong>ADVANCED</strong>：高等级证书。</li></ul></p><p>注：</p><ol><li>企业签署方(0)、个人授权签(7)、个人PIN码签(10) 指定 ADVANCED 将被拒绝，返回「企业签署方，暂不支持高等级证书」。</li><li><font color="red">合同组发起场景下，同一签署方在不同子合同中的证书等级必须一致</font>；不一致时整个合同组发起请求失败，返回「合同组中，同一个签署方，其签署证书等级要一致」。注意：不传（空字符串）与 BASIC 语义相同但会被判定为不一致，建议同一签署方在各子合同中保持写法统一。</li></ol><p>枚举值：</p><ul><li>BASIC： 基础级证书</li><li>ADVANCED： 高等级证书</li></ul><p>默认值：BASIC</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertificateLevel")]
        public string CertificateLevel{ get; set; }

        /// <summary>
        /// <p>视频核身意图配置.<br>【仅在签署认证方式指定为视频双录认证(7)，或签署证书等级指定为 ADVANCED 时有效；<br>    模板发起场景下，若模板已配置，则以模板中的配置为准】<br>  用于指定签署方的视频核身意图配置（语音问答 / 点头确认的播报文案、识别参数，以及视频核身认证次数上限）。<br>  可传递以下字段：<br>  <ul><li><strong>IntentionType</strong>：视频核身意图类型，<font color="red">必填</font>。可传递 <strong>1</strong>（QUESTION_ANSWER，问答模<br>  式，系统语音播报问题并核验签署人的语音回答）、<strong>2</strong>（NOD，点头模式，系统语音播报提示文本并由签署人点头确认）；<font color="red">传 0（UNKNOWN_INTENTION）将被拒绝</font>，返回「视频双录认证必须同时配置问答或点头模式」。</li><br>  <li><strong>IntentionQuestions</strong>：问答模式下的播报问题与标准答案列表，问答模式必填，<font color="red">当前仅支持 1<br>  轮问答</font>。每项包含 Question（系统语音播报的问题文本）与 Answers（用于自动判断回答是否命中的标准答案列表）。</li><br>  <li><strong>IntentionActions</strong>：点头模式下的播报文本列表，点头模式必填，<font color="red">当前仅支持 1 个提示文本</font>。每项包含<br>  Text（系统语音播报的文本，例如「请问您本次业务是本人自愿办理吗？如是，请点头确认。」）。</li><br>  <li><strong>RuleIdConfig</strong>：语音识别与播报配置，非必填。包含<br>  MouthOpenRecognition（用户语音回答过程中是否开启张嘴识别检测，默认不开启，仅问答模式生效）与<br>  Speed（语音播报速度，问答与点头模式均生效，取值 0 智能语速(默认) / 1 固定1倍速 / 2 固定1.2倍速 / 3 固定1.5倍速）。</li><br>  <li><strong>VideoVerifyTimesLimit</strong>：视频核身认证次数上限。</li></ul></p><p>  默认为：<br>  不传整个 Intention 时，系统自动补充「问答模式 + 预制问题与标准答案」，接口不会报错。</p><p>  注：</p><ol><li><font color="red">问答模式与点头模式互斥</font>：指定问答模式时 IntentionActions 会被置空，指定点头模式时 IntentionQuestions<br>会被置空。</li><li>文案长度与数量限制：Question / Text 按字符数限制 <font color="red">250 个字符</font>；Answers 列表最多 50 个、单个答案不超过<br>10 个字符且不可为空；问答与点头的轮数上限各为 10 轮。</li><li><font color="red">所有问答 /<br>点头文案（含系统自动补充的预制文案）均会进行敏感词校验</font>，命中敏感词时返回「视频核身意图配置有误，请重新输入后再次提交」。</li><li>用<font color="red">模板创建合同场景</font>，视频核身意图需要在配置模板时指定；模板已配置有效意图时，<font color="red">创建合同时传入的 Intention 不会生效，最终以模板配置为准</font>（模板未配置时才使用创建合同时传入的配置）。</li></ol>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Intention")]
        public Intention Intention{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ApproverType", this.ApproverType);
            this.SetParamSimple(map, prefix + "ApproverName", this.ApproverName);
            this.SetParamSimple(map, prefix + "ApproverMobile", this.ApproverMobile);
            this.SetParamSimple(map, prefix + "OrganizationName", this.OrganizationName);
            this.SetParamArrayObj(map, prefix + "SignComponents.", this.SignComponents);
            this.SetParamSimple(map, prefix + "ApproverIdCardType", this.ApproverIdCardType);
            this.SetParamSimple(map, prefix + "ApproverIdCardNumber", this.ApproverIdCardNumber);
            this.SetParamSimple(map, prefix + "NotifyType", this.NotifyType);
            this.SetParamSimple(map, prefix + "ApproverRole", this.ApproverRole);
            this.SetParamSimple(map, prefix + "ApproverRoleName", this.ApproverRoleName);
            this.SetParamArraySimple(map, prefix + "VerifyChannel.", this.VerifyChannel);
            this.SetParamSimple(map, prefix + "PreReadTime", this.PreReadTime);
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
            this.SetParamSimple(map, prefix + "ApproverSource", this.ApproverSource);
            this.SetParamSimple(map, prefix + "CustomApproverTag", this.CustomApproverTag);
            this.SetParamObj(map, prefix + "ApproverOption.", this.ApproverOption);
            this.SetParamArraySimple(map, prefix + "ApproverVerifyTypes.", this.ApproverVerifyTypes);
            this.SetParamArraySimple(map, prefix + "ApproverSignTypes.", this.ApproverSignTypes);
            this.SetParamSimple(map, prefix + "ApproverNeedSignReview", this.ApproverNeedSignReview);
            this.SetParamArrayObj(map, prefix + "AddSignComponentsLimits.", this.AddSignComponentsLimits);
            this.SetParamSimple(map, prefix + "SignInstructionContent", this.SignInstructionContent);
            this.SetParamSimple(map, prefix + "Deadline", this.Deadline);
            this.SetParamArrayObj(map, prefix + "Components.", this.Components);
            this.SetParamArraySimple(map, prefix + "SignEndpoints.", this.SignEndpoints);
            this.SetParamObj(map, prefix + "RegisterInfo.", this.RegisterInfo);
            this.SetParamSimple(map, prefix + "NotSaveContact", this.NotSaveContact);
            this.SetParamSimple(map, prefix + "ApproverEmail", this.ApproverEmail);
            this.SetParamSimple(map, prefix + "PinCode", this.PinCode);
            this.SetParamSimple(map, prefix + "CertificateLevel", this.CertificateLevel);
            this.SetParamObj(map, prefix + "Intention.", this.Intention);
        }
    }
}

